using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Api.models
{
    public class Roles
    {
        
        public Guid?Roleid { get; set; }
        public string? RoleName { get; set; }
        public string? Description { get; set; }
    }
}