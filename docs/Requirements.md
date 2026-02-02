# Requirements - Scoliosis Screen Viewer

## 项目概述
基于 .NET MVC 的前后端不分离 Web 应用程序，用于查看和管理脊柱侧弯筛查数据。

## 功能需求

### 核心功能
1. **数据库连接**: 连接 MySQL 数据库 (jzscsjk)
2. **数据展示**: 显示 `scoliosis_screen` 表的所有内容
3. **分页功能**: 支持数据分页浏览，每页显示可配置条数

### 非功能需求
1. **容器化部署**: 支持 Docker 部署
2. **跨平台**: 支持 ARM 和 X86 架构
3. **现代化 UI**: 使用 Bootstrap 5 实现响应式设计

## 技术栈
- **后端**: .NET 8 MVC
- **数据库**: MySQL 8.0
- **ORM**: Dapper (轻量级)
- **前端**: Razor Views + Bootstrap 5
- **容器化**: Docker + Docker Compose

## 数据库配置
- **服务器**: 172.16.9.38
- **端口**: 23307
- **数据库名**: jzscsjk
- **用户名**: jzscyh
- **密码**: Htut6868203@
