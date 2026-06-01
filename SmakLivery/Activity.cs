using System;
using System.ComponentModel.DataAnnotations;

namespace SmakLivery
{
    public enum ActivityIntensity
    {
        [Display(Name = "Низкая")]
        Low,
        [Display(Name = "Средняя")]
        Medium,
        [Display(Name = "Высокая")]
        High
    }

    public class Activity
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string UserFullName { get; set; } = string.Empty; // для отображения
        public string Type { get; set; } = string.Empty; // бег, ходьба, плавание
        public int Calories { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
    }

    // Новый класс User
    public class User
    {
        public long Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Goal { get; set; } = string.Empty; // похудение, набор массы, поддержание
    }
}