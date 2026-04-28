namespace ConditionalFormatSelector.Data {
    public class GridItem {
        public string Id { get; }
        public string TaskName { get; set; }
        public string Code { get; set; }
        public int Progress { get; set; }
        public DateTime Created { get; set; }
        public bool IsUrgent { get; set; }
        public GridItem(string taskName, string code, int progress, DateTime created, bool isUrgent) {
            Id = Guid.NewGuid().ToString();
            TaskName = taskName;
            Code = code;
            Progress = progress;
            Created = created;
            IsUrgent = isUrgent;
        }

        public static List<GridItem> GetData() {
            List<GridItem> items = new List<GridItem>();
            Random random = new Random(42);
            string[] codes = new[] { "AAA", "AAB", "AAC", "BBB", "BBC", "CCC", "DDD", "EEE", "FFF", "GGG" };

            for (int i = 1; i <= 200; i++) {
                string taskName = $"Task {i}";
                string code = codes[i % codes.Length];
                int progress = random.Next(0, 101);
                int daysAgo = random.Next(1, 365);
                DateTime created = DateTime.Now.AddDays(-daysAgo);
                bool isUrgent = random.Next(0, 100) < 30;

                items.Add(new GridItem(taskName, code, progress, created, isUrgent));
            }

            return items;
        }
    }
}
