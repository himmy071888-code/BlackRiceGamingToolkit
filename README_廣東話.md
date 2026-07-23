# Black Rice Gaming Toolkit Ultimate v1.0

呢個係由 PowerShell 版本重寫嘅真正 C# WPF Windows 專案。

## 已完成功能

- 專業黑紫側邊欄介面
- Dashboard
- CPU / RAM / SSD / CPU / GPU 系統資料
- Safe Game Booster
- Windows Game Mode
- 關閉 Xbox 背景錄影
- 關閉滑鼠加速
- High Performance 電源模式
- DNS Flush
- Deep Cleaner
- DirectX / NVIDIA Shader Cache
- Chrome / Edge / Discord Cache
- Crash Dump / Windows Error Report
- 大檔案掃描
- 500MB / 1GB / 5GB / 10GB 篩選
- DISM + SFC
- 一鍵還原主要設定
- UI 操作期間有進度狀態
- 重型掃描放到背景執行，避免介面卡死
- 日誌記錄

## 安全設計

本程式不會：

- 關閉 Windows Defender
- 關閉 Firewall
- 停用 Windows Update
- 修改 BIOS
- 超頻
- 自動刪除大型個人檔案
- 使用不明 Registry「神優化」

大檔案掃描目前只顯示結果，不會提供一鍵刪除，避免誤刪 Windows 或遊戲重要檔案。

## 如何開啟及編譯

需要 Windows 10/11 同 Visual Studio 2022 或更新版本。

1. 安裝 Visual Studio
2. 安裝 workload：`.NET desktop development`
3. 解壓縮專案
4. 雙擊 `BlackRiceGamingToolkit.csproj`
5. 等待 NuGet 還原
6. 選擇 `Release`
7. 按 Build → Build Solution
8. 輸出通常位於：

`bin\Release\net8.0-windows\`

## 發佈單一 EXE

在 Visual Studio Terminal 執行：

```powershell
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

輸出位於：

`bin\Release\net8.0-windows\win-x64\publish\`

## 下一階段建議

- 重複檔案搜尋
- Steam / Riot / Epic 遊戲容量偵測
- SSD SMART 健康
- 更完整 Gaming Score
- 自動更新
- 安裝程式
- 數碼簽名
