namespace LAB05.Bai05
{
    /// <summary>
    /// Đại diện cho một món ăn được đóng góp qua email và lưu trong cơ sở dữ liệu.
    /// </summary>
    public class FoodItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ImageSource { get; set; } = string.Empty;
        public byte[]? ImageData { get; set; }
        public string Contributor { get; set; } = "Người ẩn danh";
        public string MessageId { get; set; } = string.Empty;
    }
}
