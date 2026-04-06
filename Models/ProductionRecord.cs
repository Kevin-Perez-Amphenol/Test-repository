using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Models
{
    public class ProductionRecord
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [StringLength(260)]
        [Column("Source_File")]
        public string SourceFile { get; set; } = string.Empty;

        [Column("TEST_DATE", TypeName = "date")]
        public DateTime TestDate { get; set; }

        [Column("TEST_TIME")]
        public TimeSpan TestTime { get; set; }

        [Column("TEST_RESULTS")]
        [StringLength(20)]
        public string? TestResults { get; set; }

        [Column("RESISTANCE")]
        public double? Resistance { get; set; }

        [Column("CAPACITANCE")]
        public double? Capacitance { get; set; }

        [Column("RESISTANCE_LIMIT_LOWER")]
        public double? ResistanceLimitLower { get; set; }

        [Column("RESISTANCE_LIMIT_UPPER")]
        public double? ResistanceLimitUpper { get; set; }

        [Column("CAPACITANCE_LIMIT_LOWER")]
        public double? CapacitanceLimitLower { get; set; }

        [Column("CAPACITANCE_LIMIT_UPPER")]
        public double? CapacitanceLimitUpper { get; set; }

        [Column("READING_TYPE")]
        [StringLength(50)]
        public string? ReadingType { get; set; }

        [Column("Imported_At")]
        public DateTime ImportedAt { get; set; }

        [Column("File_Offset")]
        public long FileOffset { get; set; }
    }
}