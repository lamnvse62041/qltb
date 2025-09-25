namespace ApiDotNetDemo.Models
{
    public class Ticket
    {
        public int TicketID { get; set; }
        public string? EmployeeID { get; set; }
        public string? DeviceCode { get; set; } = null!;
        //public string? DeviceType { get; set; }
        //public string? Status { get; set; } = "Mới";
        public string? Description { get; set; }
        public string? AssignedIT { get; set; } = "Chưa gán";
        public DateTime CreatedAt { get; set; } = DateTime.Now;   
        public DateTime? ClosedAt { get; set; }
        public string? ITNote { get; set; }
        public string? RepairDetail { get; set; }
        public string? AdminConfirm { get; set; } = "Chưa Xác nhận";
        public string? TempDevice { get; set; } = "Không";
        public string? UserConfirm { get; set; } = "Đang chờ xác nhận";

    }
}
