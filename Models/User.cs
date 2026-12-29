using System;
using System.Collections.Generic;
using System.Text;

namespace FitAgent.Models
{
    public class User
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string UEmail { get; set; } = string.Empty;
        public string UPassword { get; set; } = string.Empty;
        public string? UserImageBase64 { get; set; }
        public string Phone { get; set; } = string.Empty;
        public TrainingProfile? TrainingProfile { get; set; }
        public bool IsAdmin { get; set; } = false;
    }
}
