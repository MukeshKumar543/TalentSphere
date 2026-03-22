namespace InfoSoftModel
{
    public class BookDetailsModel
    {
        public int Id { get; set; } 

        public string Title { get; set; }

        public string Author { get; set; }

        public string ISBN { get; set; }

        public string Publisher { get; set; }

        public int PublishedYear { get; set; }

        public int TotalCopies { get; set; }

        public int AvailableCopies { get; set; }
        public int IsActive {  get; set; }
        public int IsDeleted {  get; set; }
        public int CreatedBy {  get; set; }
        public string CreatedOn { get; set; }
        public int UpdatedBy {  get; set; }
        public string UpdatedOn {  get; set; }
        
    }
}
