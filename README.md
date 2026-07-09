# Blazor Grid – Apply Conditional Formatting at Runtime

The DevExpress Blazor Grid supports custom styles applied during component render (using the [CustomizeElement](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxGrid.CustomizeElement) event). This example implements runtime formatting support. Users can right-click a column header to create, modify, or remove formatting rules in the UI (without source code modifications).

![Blazor Grid - Cells Formatted Based on a Condition](./result.png)

## Implementation Details

### Define Custom Styles

In the _wwwroot/css_ folder, create a stylesheet that stores CSS rules that users can apply to Grid regions. We recommend the use of public design tokens as described in the following help topic: [CSS Variables in Fluent Themes](https://docs.devexpress.com/Blazor/405705/styling-and-themes/fluent-theme-customization/fluent-css-variables).

You can review design token usage for this example in the following file: [conditional.format.css](./CS/wwwroot/css/conditional.format.css).

### Implement a Format Object

1. Create a [SimpleFormat](./CS/Data/SimpleFormat.cs) class to store the following information:
    * The target column's [FieldName](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxGridDataColumn.FieldName)
    * [Conditions](./CS/Data/ConditionInfo.cs)
    * [Custom style information](./CS/Data/FormatStyleInfo.cs)

    In this example, the following predefined conditions are used:
    * The filter condition. In this example, [Filter Criteria API](https://docs.devexpress.com/CoreLibraries/17541/devexpress-data-library) is used to evaluate the specified condition.
        ```cs
        public static bool EvaluateFilterCriteria(SimpleFormat format, GridCustomizeElementEventArgs args) {
            if(format.Condition is not FilterConditionInfo filterInfo)
                return false;
            object dataItem = args.Grid.GetDataItem(args.VisibleIndex);
            var evaluator = new ExpressionEvaluator(
                new EvaluatorContextDescriptorDefault(dataItem.GetType()),
                filterInfo.FilterCriteria
            );
            return (bool)evaluator.Evaluate(dataItem);
        }
        ```
    * Conditions based on summary (greater/less than total summary). Such conditions may be of use if you want to evaluate values across the entire data set (for example, averages). You can add your own custom conditions as your needs dictate.

    ```cs
    public enum ConditionType {
        Filter,
        GreaterThanTotalSummary,
        LessThanTotalSummary
    }

    public class SimpleFormat {
        public SimpleFormat(string columnFieldName, ConditionInfo condition, FormatStyleInfo? style) {
            FormatId = Guid.NewGuid().ToString();
            ColumnFieldName = columnFieldName;
            Condition = condition;
            Style = style;
        }
        public string FormatId { get; }
        public ConditionInfo Condition { get; set; }
        public FormatStyleInfo? Style { get; set; }
        public string ColumnFieldName { get; set; }
    }
    ```

1. [Evaluate](./CS/Data/ConditionalFormatHelper.cs#L16) whether the style should be applied to the [current element](./CS/Data/GridItem.cs) based on the [specified condition](./CS/Data/ConditionInfo.cs).

    ```cs
    public static bool Evaluate(SimpleFormat format, GridCustomizeElementEventArgs args) {
        switch(format.Condition.ConditionType) {
            case ConditionType.Filter:
                return EvaluateFilterCriteria(format, args);
            case ConditionType.GreaterThanTotalSummary:
                return EvaluateGreaterThanTotalSummary(format, args);
            case ConditionType.LessThanTotalSummary:
                return EvaluateLessThanTotalSummary(format, args);
            default:
                return false;
        }
    }
    ```

    Review the following file for additional implementation details: [ConditionalFormatHelper.cs](./CS/Data/ConditionalFormatHelper.cs).

1. In the [SimpleFormat](./CS/Data/SimpleFormat.cs) class, implement a method that calls the evaluation method and applies CSS rules.

    ```cs
    public class SimpleFormat {
        public void ApplyStyle(GridCustomizeElementEventArgs args) {
            bool isTargetDataCell = args.ElementType == GridElementType.DataCell && args.Column is IGridDataColumn column && column.FieldName == ColumnFieldName;
            if(isTargetDataCell) {
                bool shouldApply = ConditionalFormatHelper.Evaluate(this, args);
                if(shouldApply) {
                    if(!string.IsNullOrEmpty(args.CssClass))
                        args.CssClass += " ";
                    if(Style != null)
                        args.CssClass += Style.CssClassName;
                }
            }
        }
    }
    ```

### Create a Format Selector Component

1. Create a UI that allows users to configure conditions and styles as a separate Razor component.
1. Check if specified conditions are valid. 
1. Process apply, cancel, and remove operations. After each operation, invoke the [FormatsChanged](./CS/Components/ConditionalFormatSelector.razor#L49) callback.
1. Add a newly created component to the _Index.razor_ page. In the `FormatsChanged` handler, call the `StateHasChanged` method to re-render the page after new styles are applied.

    ```html
    <ConditionalFormatSelector @ref="formatSelectorRef"
                            TModel="GridItem"
                            Formats="@formats"
                            FormatsChanged="OnFormatsChanged"
                            FormatStyles="formatStyles" />

    @code {
        private void OnFormatsChanged() {
            StateHasChanged();
        }
    }
    ```

Review the following file for implementation details: [ConditionalFormatSelector.razor](./CS/Components/ConditionalFormatSelector.razor).

### Set Up a Grid

1. Add a `DxGrid` to the _Index.razor_ page and populate it with data.
1. _Optional_. Add a [TotalSummary](https://docs.devexpress.com/Blazor/404471/components/grid/data-shaping/summary) if you want to use conditions related to the entire data set.
1. Enable the Grid's context menu in desired regions using the [ContextMenus](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxGrid.ContextMenus) property.
1. Handle the [CustomizeContextMenu](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxGrid.CustomizeContextMenu) event to add custom items to the context menu (**Conditional Formatting**, **Apply New Format**, and **Clear Formatting**).
1. Process context menu item clicks.
1. Handle the [CustomizeElement](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxGrid.CustomizeElement) to apply styles specified by a user.

```html
<DxGrid Data="@data"
        ContextMenus="GridContextMenus.All"
        CustomizeContextMenu="CustomizeContextMenu"
        CustomizeElement="OnCustomizeElement">
    <Columns>
        @* ... *@
    </Columns>
    <TotalSummary>
        <DxGridSummaryItem SummaryType="GridSummaryItemType.Avg" 
                           FieldName="Progress" 
                           Name="AverageProgress" />
    </TotalSummary>
</DxGrid>

@code {
    List<SimpleFormat> formats = SimpleFormat.GenerateTestFormats("Progress", 20, "Red Background", 80, "Green Background");
    
    private void CustomizeContextMenu(GridCustomizeContextMenuEventArgs args) {
        args.Items.Clear();

        if (args.Context is GridHeaderCommandContext headerContext && headerContext.Column is IGridDataColumn column) {
            var formatItem = args.Items.AddCustomItem("Conditional Formatting");
            formatItem.Items.AddCustomItem("Apply New Format", () => { formatSelectorRef?.AddNewFormat(column.FieldName); });
            foreach (SimpleFormat format in formats.Where(f => f.ColumnFieldName == column.FieldName)) {
                formatItem.Items.AddCustomItem(format.ToString(), () => { formatSelectorRef?.EditFormat(format.FormatId); });
            }
            formatItem.Items.AddCustomItem("Clear Formatting", () => { formatSelectorRef?.ClearAllColumnFormats(column.FieldName); });
        }
    }

    private void OnCustomizeElement(GridCustomizeElementEventArgs args) {
        foreach (var format in formats) {
            format.ApplyStyle(args);
        }
    }
}
```

## Files to Review

- [Index.razor](./CS/Components/Pages/Index.razor)
- [ConditionalFormatSelector.razor](./CS/Components/ConditionalFormatSelector.razor)
- [ConditionalFormatHelper.cs](./CS/Data/ConditionalFormatHelper.cs)
- [SimpleFormat.cs](./CS/Data/SimpleFormat.cs)
- [ConditionInfo.cs](./CS/Data/ConditionInfo.cs)
- [FormatStyleInfo.cs](./CS/Data/FormatStyleInfo.cs)
- [conditional.format.css](./CS/wwwroot/css/conditional.format.css)

## Documentation

- [DevExpress Design System Foundation](https://docs.devexpress.com/DesignSystem/405636/foundation)
- [CSS Variables in Fluent Themes](https://docs.devexpress.com/Blazor/405705/styling-and-themes/fluent-theme-customization/fluent-css-variables)
- [DxGrid.CustomizeElement](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxGrid.CustomizeElement)
- [DxGrid.CustomizeContextMenu](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxGrid.CustomizeContextMenu)

## More Examples

- [Blazor Grid - Customize cell appearance based on custom conditions](https://github.com/DevExpress-Examples/blazor-grid-conditional-formatting)
- [Blazor Grid - Customize Context Menu](https://github.com/DevExpress-Examples/blazor-grid-show-context-menu)
