using ConditionalFormatSelector.Data;
using DevExpress.Blazor;
using DevExpress.Data.Filtering.Helpers;

namespace ConditionalFormat.Data {
    public class ConditionalFormatHelper {
        public static List<FormatStyleInfo> GetFormatStyles() {
            return new List<FormatStyleInfo> {
                new FormatStyleInfo("Red Background", "conditional-format-background-red"),
                new FormatStyleInfo("Green Background", "conditional-format-background-green"),
                new FormatStyleInfo("Yellow Background", "conditional-format-background-yellow"),
                new FormatStyleInfo("Red Text", "conditional-format-text-red"),
                new FormatStyleInfo("Green Text", "conditional-format-text-green")
            };
        }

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

        public static bool EvaluateFilterCriteria(SimpleFormat format, GridCustomizeElementEventArgs args) {
            object dataItem = args.Grid.GetDataItem(args.VisibleIndex);
            FilterConditionInfo? filterInfo = format.Condition as FilterConditionInfo;
            if(filterInfo == null)
                return false;

            ExpressionEvaluator evaluator = new ExpressionEvaluator(
                new EvaluatorContextDescriptorDefault(dataItem.GetType()),
                filterInfo.FilterCriteria
            );
            object result = evaluator.Evaluate(dataItem);
            return (bool)result;
        }

        public static bool EvaluateGreaterThanTotalSummary(SimpleFormat format, GridCustomizeElementEventArgs args) {
            object dataItem = args.Grid.GetDataItem(args.VisibleIndex);
            SummaryConditionInfo? summaryInfo = format.Condition as SummaryConditionInfo;
            if(summaryInfo == null)
                return false;

            double value = Convert.ToDouble(dataItem?.GetType()?.GetProperty(summaryInfo.FieldName)?.GetValue(dataItem));
            DxGridSummaryItem? totalSummaryItem = null;
            foreach(DxGridSummaryItem item in args.Grid.GetTotalSummaryItems()) {
                if(item.Name == summaryInfo.SummaryName) {
                    totalSummaryItem = item;
                    break;
                }
            }
            if(totalSummaryItem == null)
                return false;

            double average = Convert.ToDouble(args.Grid.GetTotalSummaryValue(totalSummaryItem));
            return value > average;
        }

        public static bool EvaluateLessThanTotalSummary(SimpleFormat format, GridCustomizeElementEventArgs args) {
            object dataItem = args.Grid.GetDataItem(args.VisibleIndex);
            SummaryConditionInfo? summaryInfo = format.Condition as SummaryConditionInfo;
            if(summaryInfo == null)
                return false;

            double value = Convert.ToDouble(dataItem?.GetType()?.GetProperty(summaryInfo.FieldName)?.GetValue(dataItem));
            DxGridSummaryItem? totalSummaryItem = null;
            foreach(DxGridSummaryItem item in args.Grid.GetTotalSummaryItems()) {
                if(item.Name == summaryInfo.SummaryName) {
                    totalSummaryItem = item;
                    break;
                }
            }
            if(totalSummaryItem == null)
                return false;

            double average = Convert.ToDouble(args.Grid.GetTotalSummaryValue(totalSummaryItem));
            return value < average;
        }
    }
}
