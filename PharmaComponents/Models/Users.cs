using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;



namespace PharmaComponents.Models
{
    public class Users: IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public string? RequestedRole { get; set; }

        public bool IsApproved { get; set; } = false;
    }
}
