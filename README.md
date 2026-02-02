# 脊柱侧弯筛查数据查看系统

## 1. How to Run

```bash
# 进入项目目录
cd 562

# 构建并启动（首次启动需等待数据库初始化约30秒）
docker compose up --build -d

# 查看服务状态
docker compose ps

# 停止服务
docker compose down
```

启动成功后访问：**http://localhost:8081**

---

## 2. Services

| 服务 | 端口 | 说明 |
|------|------|------|
| backend | 8081 | .NET 8 MVC Web 应用 |
| mysql | 3306 (内部) | MariaDB 10.11 数据库 |

---

## 3. 测试账号

本系统**无需登录**，直接访问 http://localhost:8081 即可查看数据。

---

## 4. 提示词内容

> 给我做一个 .NET MVC 前后端不分离的 Web 网页程序，程序中要能连接 MySQL 数据库，数据库连接相关设置是 `server=172.16.9.38;Port=23307;Database=jzscsjk;Uid=jzscyh;Pwd=Htut6868203@`，连接数据库后，要在界面显示数据库中 `scoliosis_screen` 表的内容，要有分页功能。

---

## 5. 项目介绍

### 功能说明
- 展示 `scoliosis_screen` 表中的学生脊柱侧弯筛查数据
- 支持分页浏览（10/20/50/100 条每页）
- 响应式设计，适配 PC 和移动端
- PC 端显示表格视图，移动端显示卡片视图

### 数据说明
**本项目使用模拟数据**，共 25 条测试记录，包含学生姓名、性别、年龄、学校、筛查结果等字段。数据在容器首次启动时通过 `init.sql` 自动导入。

### 技术栈
- 后端：.NET 8 MVC + Dapper
- 数据库：MariaDB 10.11
- 前端：Razor Views + Bootstrap 5
- 容器化：Docker（支持 ARM64 和 AMD64）

### 项目结构
```
562/
├── backend/           # .NET MVC 项目
│   ├── Controllers/   # 控制器
│   ├── Models/        # 数据模型
│   ├── Views/         # Razor 视图
│   ├── init.sql       # 数据库初始化脚本
│   └── Dockerfile
├── docker-compose.yml
├── .gitignore
└── README.md
```
