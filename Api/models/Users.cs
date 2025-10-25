using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api.Models
{
    public class Users
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid UserId { get; set; }
        public string? FName { get; set; }
        public string? MName { get; set; }
        public string? LName { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
    }
    public class AuthRequest
    {
        public string? UserName { get; set; }
        public string? Password { get; set; }
    }
    public class AuthResponse
    {
        public string? Token { get; set; }
        public Guid UserId { get; set; }
        public Guid Roleid { get; set; }
        public string? UserName { get; set; }
    }
}