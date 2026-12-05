using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceAdapters_Adapters.Dtos
{
    public class PostServiceDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
    }
}
