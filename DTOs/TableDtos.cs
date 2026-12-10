using System;
using System.ComponentModel.DataAnnotations;

namespace ChannelApp.DTOs
{
    public class CreateTableRequest
    {
        [Required(ErrorMessage = "TableNumber is required")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "TableNumber must be between 1 and 50 characters")]
        public string TableNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "QrCodeToken is required")]
        [StringLength(256, MinimumLength = 10, ErrorMessage = "QrCodeToken must be between 10 and 256 characters")]
        public string QrCodeToken { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "LocationDescription cannot exceed 250 characters")]
        public string? LocationDescription { get; set; }
    }

    public class TableResponse
    {
        public int Id { get; set; }
        public string TableNumber { get; set; } = string.Empty;
        public string QrCodeToken { get; set; } = string.Empty;
        public string? LocationDescription { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
