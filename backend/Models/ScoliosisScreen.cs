using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

/// <summary>
/// 脊柱侧弯筛查数据模型
/// 注意：字段名需要与数据库表字段对应
/// </summary>
public class ScoliosisScreen
{
    [Column("id")]
    public long Id { get; set; }
    
    [Column("student_id")]
    public string? StudentId { get; set; }
    
    [Column("student_name")]
    public string? StudentName { get; set; }
    
    [Column("gender")]
    public string? Gender { get; set; }
    
    [Column("age")]
    public int? Age { get; set; }
    
    [Column("grade")]
    public string? Grade { get; set; }
    
    [Column("class_name")]
    public string? ClassName { get; set; }
    
    [Column("school")]
    public string? School { get; set; }
    
    [Column("screening_date")]
    public DateTime? ScreeningDate { get; set; }
    
    [Column("result")]
    public string? Result { get; set; }
    
    [Column("degree")]
    public string? Degree { get; set; }
    
    [Column("recommendation")]
    public string? Recommendation { get; set; }
    
    [Column("remarks")]
    public string? Remarks { get; set; }
    
    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }
    
    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }
}
