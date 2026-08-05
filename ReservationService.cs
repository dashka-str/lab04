using System;

namespace LibraryReservation
{
    public class ReservationService
    {
        public ReservationResult ReserveBook(Book book, Member member)
        {
            if (book == null)
                return new ReservationResult(false, "Reservation failed: book details are required.
                "); 
                ed."); 
if (member == null)
                return new ReservationResult(false, "Reservation failed: member details are requir
if (book.IsReserved)
                return new ReservationResult(false, $"Reservation failed: '{book.Title}' is already re
                served."); 
                book.MarkAsReserved();
            return new ReservationResult(true, $"Reservation successful: '{book.Title}' has been 
            reserved for { member.FullName}."); 
}
    }
}
