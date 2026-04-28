using ConditionalFormat.Data;
using DevExpress.Data.Filtering;

namespace ConditionalFormatSelector.Data {
    public class ConditionInfo {
        public ConditionInfo(ConditionType conditionType, string conditionName) {
            ConditionType = conditionType;
            ConditionName = conditionName;
        }
        public ConditionType ConditionType { get; set; }
        public string ConditionName { get; set; }
    }

    public class FilterConditionInfo : ConditionInfo {
        public FilterConditionInfo(string conditionName, CriteriaOperator filterCriteria) : base(ConditionType.Filter, conditionName) {
            FilterCriteria = filterCriteria;
        }
        public CriteriaOperator FilterCriteria { get; set; }
    }
    public class SummaryConditionInfo : ConditionInfo {
        public SummaryConditionInfo(ConditionType conditionType, string conditionName, string fieldName, string summaryName) : base(conditionType, conditionName) {
            FieldName = fieldName;
            SummaryName = summaryName;
        }
        public string FieldName { get; set; }
        public string SummaryName { get; set; }
    }
}
