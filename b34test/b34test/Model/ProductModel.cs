namespace b34test.Model
{
    public class ProductModel
    {
        public int ProdId { get; set; }
        public string ProdName { get; set; } = string.Empty;
        public string ProdCategory { get; set; } = string.Empty;
        public bool IsProdActive { get; set; }
        public float ProdPrcice { get; set; }
    }

    public class APIResposneModel
    {
        public bool Result { get; set; }
        public Object Data { get; set; }
        public string Message { get; set; }
    }
}
