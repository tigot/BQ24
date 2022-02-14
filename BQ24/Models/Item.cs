using System;

namespace BQ24.Models
{
    public class Item
    {
        public string Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "НОВАЯ";
        public string StartDate { get; set; } = DateTime.Now.ToString("dd:MM:yyyy HH:mm");
        public string EndDate { get; set; } = string.Empty;
        public string Employee { get; set; }  = "Арман";
        public string ToEmployee { get; set; } = "Сергей";
    }
}