namespace FluentButton
{
    public class MenuModel
    {
        public int MenuID { get; set; }
        public int? ParentID { get; set; }
        public string MenuName { get; set; }
        public string FormName { get; set; }
        public int MenuOrder { get; set; }
        public string UseYN { get; set; }
        public string Description { get; set; }
        public string CreateUser { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
