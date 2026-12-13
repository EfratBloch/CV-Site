using System;
using System.Collections.Generic;
using System.Text;

namespace CV_Site.Service.Models
{
    public class RepositoryDto
    {
        public string Name { get; set; } = string.Empty;
        public string Owner { get; set; } = string.Empty;
        public string? Description { get; set; }

        public string HtmlUrl { get; set; } = string.Empty;
        public string? Homepage { get; set; }

        public List<string> Languages { get; set; } = new();
        public DateTimeOffset? LastCommitDate { get; set; }
        public int Stars { get; set; }
        public int PullRequestsCount { get; set; }
    }
}
