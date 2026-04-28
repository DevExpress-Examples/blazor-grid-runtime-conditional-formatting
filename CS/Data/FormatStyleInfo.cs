namespace ConditionalFormatSelector.Data {
    public class FormatStyleInfo {
        public FormatStyleInfo(string formatName, string? cssClassName) {
            FormatName = formatName;
            CssClassName = cssClassName ?? string.Empty; 
        }
        public string FormatName { get; set; }
        public string CssClassName { get; set; }
    }
}
