using System.Collections.Generic;
using WebApplication3.Models;

namespace WebApplication3.ViewModels
{
    public class ProductionSearchVm
    {
        public string? SourceFile { get; set; }
        public string? TestResults { get; set; }
        public string? ReadingType { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public int TotalCount { get; set; }
        public int PassCount { get; set; }
        public int FailCount { get; set; }
        public string? LatestFile { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 15;
        public int TotalPages { get; set; }

        public List<ProductionRecord> Items { get; set; } = new();
    }
}