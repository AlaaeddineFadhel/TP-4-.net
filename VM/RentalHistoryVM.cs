using TP1.Models;

namespace TP1.VM;

public class RentalHistoryVM
{
    public Rental location{ get; set; }
    public string title{ get; set; }
    public DateTime rentedAt { get; set; }
    
}