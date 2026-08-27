using System;
using System.Collections.Generic;
using System.Text;

namespace RxMartBd.Core.Entities
{
    public class CmsContent : BaseEntity
    {
        public string SectionKey { get; set; } = string.Empty; // e.g., "home_slider_1"
        public string Title { get; set; } = string.Empty;
        public string BodyContent { get; set; } = string.Empty;
    }
}
