# 使用官方 .NET SDK 镜像进行编译 (支持 ARM64 和 AMD64)
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG TARGETARCH
WORKDIR /src

# 复制项目文件并还原依赖
COPY *.csproj ./
RUN dotnet restore -a $TARGETARCH

# 复制所有源代码并编译
COPY . .
RUN dotnet publish -c Release -a $TARGETARCH -o /app/publish --no-restore

# 使用运行时镜像 (支持 ARM64 和 AMD64)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# 设置环境变量
ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_ENVIRONMENT=Production
ENV TZ=Asia/Shanghai

# 从编译阶段复制发布文件
COPY --from=build /app/publish .

# 暴露端口
EXPOSE 80

# 设置入口点
ENTRYPOINT ["dotnet", "backend.dll"]
