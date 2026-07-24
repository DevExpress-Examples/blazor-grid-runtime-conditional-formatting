<!-- default badges list -->
![](https://img.shields.io/endpoint?url=https://codecentral.devexpress.com/api/v1/VersionRange/1217862676/26.1.3%2B)
[![](https://img.shields.io/badge/Open_in_DevExpress_Support_Center-FF7200?style=flat-square&logo=DevExpress&logoColor=white)](https://supportcenter.devexpress.com/ticket/details/T1332730)
[![](https://img.shields.io/badge/📖_How_to_use_DevExpress_Examples-e9f6fc?style=flat-square)](https://docs.devexpress.com/GeneralInformation/403183)
[![](https://img.shields.io/badge/💬_Leave_Feedback-feecdd?style=flat-square)](#does-this-example-address-your-development-requirementsobjectives)
<!-- default badges end -->
# Blazor Grid – Apply Conditional Formatting at Runtime

This example allows users to specify and apply conditional formatting rules at runtime. The format editor appears on-screen when a user right-clicks a column header. Once the user specifies required rules and styles, the [CustomizeElement](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxGrid.CustomizeElement) event applies desired styles to data cells.

![Blazor Grid - Cells Formatted Based on a Condition](./result.png)

## Implementation Details

### Define Custom Styles

In the wwwroot/css folder, create a stylesheet to store CSS rules users can apply to Grid regions. We recommend the use of public design tokens when constructing styles. Review the following help topic for additional information in this regard: [CSS Variables in Fluent Themes](https://docs.devexpress.com/Blazor/405705/styling-and-themes/fluent-theme-customization/fluent-css-variables).

To review design token usage in this example, see the following file: [conditional.format.css](./CS/wwwroot/css/conditional.format.css).

### Implement a Format Object

1. Create a [SimpleFormat](./CS/Data/SimpleFormat.cs) class to store the following information:
    * The target column's [FieldName](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxGridDataColumn.FieldName)
    * [Conditions](./CS/Data/ConditionInfo.cs)
    * [Custom style information](./CS/Data/FormatStyleInfo.cs)

    This example allows users to specify the following condition types:
    * Build your own condition. This example uses a standalone Filter Builder component for the condition builder UI and then evaluates the resulting rule using the [Filter Criteria API](https://docs.devexpress.com/CoreLibraries/17541/devexpress-data-library).
    * Cell value is greater than or less than the total summary (average).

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

    Review the following file for implementation details: [ConditionalFormatHelper.cs](./CS/Data/ConditionalFormatHelper.cs).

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

1. Create a Razor component (the UI designed to configure conditions and styles).
1. Check if specified conditions are valid. 
1. Process "Apply", "Cancel", and "Remove" operations. After each operation, invoke the [FormatsChanged](./CS/Components/ConditionalFormatSelector.razor#L49) callback.
1. Add the newly created component to the _Index.razor_ page. In the `FormatsChanged` handler, call the `StateHasChanged` method to re-render the page after new styles are applied.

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
1. Add a [TotalSummary](https://docs.devexpress.com/Blazor/404471/components/grid/data-shaping/summary) that will be used as a reference value in summary-based conditions.
1. Enable the Grid's context menu using the [ContextMenus](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxGrid.ContextMenus) property.
1. Handle the [CustomizeContextMenu](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxGrid.CustomizeContextMenu) event to add custom items to the context menu (**Conditional Formatting**, **Apply New Format**, and **Clear Formatting**).
1. Process context menu item clicks.
1. Handle the [CustomizeElement](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxGrid.CustomizeElement) event to apply user-specified styles.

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
<!-- feedback -->
## Does This Example Address Your Development Requirements/Objectives?

[<img src="https://www.devexpress.com/support/examples/i/yes-button.svg"/>](https://www.devexpress.com/support/examples/survey.xml?utm_source=github&utm_campaign=draft-blazor-grid-conditional-format-selector&~~~was_helpful=yes) [<img src="https://www.devexpress.com/support/examples/i/no-button.svg"/>](https://www.devexpress.com/support/examples/survey.xml?utm_source=github&utm_campaign=draft-blazor-grid-conditional-format-selector&~~~was_helpful=no)

(you will be redirected to DevExpress.com to submit your response)
<!-- feedback end -->
