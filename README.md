# WAV 音效播放器

## 專案簡介
使用 C# WinForms 開發的 WAV 音效播放器，提供瀏覽、播放、重複播放、停止功能。

## 開發環境
- Visual Studio 2019/2022
- .NET Framework 4.7.2+
- C# Windows Forms

## 功能說明
| 功能 | 說明 |
|------|------|
| 瀏覽 | 開啟檔案對話方塊選取 .wav 檔案 |
| 播放一次 | 播放音效一次 |
| 重複播放 | 循環播放音效 |
| 停止 | 停止播放 |
| 結束 | 關閉程式並確認 |

## 執行步驟
1. 用 Visual Studio 開啟 WAVPlayer.sln
2. 按 F5 編譯執行
3. 點擊「瀏覽」選取 .wav 檔案
4. 點擊「播放一次」或「重複播放」

## 程式截圖
### 主程式畫面
![主程式畫面](程式碼截圖.png)

### 輸出頁面截圖
![輸出頁面截圖](輸出頁面截圖.png)

## 核心程式碼
```csharp
// 播放一次
SoundPlayer player = new SoundPlayer();
player.SoundLocation = txtPath.Text;
player.Load();
player.Play();

// 重複播放
SoundPlayer player2 = new SoundPlayer(txtPath.Text);
player2.PlayLooping();

// 停止播放
FileStream fs = new FileStream(txtPath.Text, FileMode.Open);
SoundPlayer player3 = new SoundPlayer(fs);
player3.Stop();
fs.Close();
