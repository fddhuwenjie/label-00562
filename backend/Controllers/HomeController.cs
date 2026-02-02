using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using Dapper;
using backend.Models;
using System.Diagnostics;

namespace backend.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IConfiguration _configuration;

    public HomeController(ILogger<HomeController> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<IActionResult> Index(int page = 1, int pageSize = 10)
    {
        try
        {
            // 确保分页参数有效
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            var connectionString = _configuration.GetConnectionString("DefaultConnection") 
                ?? DatabaseConfig.ConnectionString;

            await using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            // 获取总记录数
            var countSql = "SELECT COUNT(*) FROM scoliosis_screen";
            var totalCount = await connection.ExecuteScalarAsync<int>(countSql);

            // 计算偏移量
            var offset = (page - 1) * pageSize;

            // 分页查询（使用别名映射到模型属性）
            var dataSql = @"SELECT 
                id as Id,
                student_id as StudentId,
                student_name as StudentName,
                gender as Gender,
                age as Age,
                grade as Grade,
                class_name as ClassName,
                school as School,
                screening_date as ScreeningDate,
                result as Result,
                degree as Degree,
                recommendation as Recommendation,
                remarks as Remarks,
                created_at as CreatedAt,
                updated_at as UpdatedAt
                FROM scoliosis_screen ORDER BY id LIMIT @PageSize OFFSET @Offset";
            var items = (await connection.QueryAsync<ScoliosisScreen>(dataSql, new { PageSize = pageSize, Offset = offset })).ToList();

            var result = new PagedResult<ScoliosisScreen>
            {
                Items = items,
                CurrentPage = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };

            return View(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取数据失败");
            ViewBag.ErrorMessage = $"数据库连接或查询失败: {ex.Message}";
            return View(new PagedResult<ScoliosisScreen>());
        }
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
