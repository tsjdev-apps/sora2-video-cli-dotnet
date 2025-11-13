# 🎬 Sora2 Video CLI

A .NET console application for generating AI videos using OpenAI’s Sora-2 model.
Built with `Spectre.Console` for a beautiful, interactive CLI experience and with `OpenAI` for communicating with the *OpenAI API*.

![dotnet](https://img.shields.io/badge/.NET-10.0-blueviolet?logo=dotnet&logoColor=white)
![spectre.console](https://img.shields.io/badge/Spectre.Console-Interactive%20CLI-green?logo=terminal&logoColor=white)
![sora-2](https://img.shields.io/badge/OpenAI-Sora--2-black?logo=openai&logoColor=white)
![license](https://img.shields.io/badge/License-MIT-yellow.svg)

## 🚀 Overview

**Sora2 Video CLI** lets you create short, AI-generated videos directly from text prompts using OpenAI’s new /videos endpoint.

## 🧰 Requirements

- .NET 10 SDK or later
- A valid **OpenAI API key** with access to the **Sora-2**/**Sora-2 Pro** model
- Internet connection (for API calls)

## ⚙️ Installation

Clone the repository and restore dependencies:

```bash
git clone https://github.com/tsjdev-apps/sora2-video-cli-dotnet
cd sora2-video-cli-dotnet
dotnet restore
```

## ▶️ Run the Application

```bash
dotnet run
```

Then simply follow the interactive prompts in your terminal:

1. Enter your **OpenAI API key**
1. Choose the **video model**
1. Select **video size**
1. Choose **duration (seconds)**
1. Enter your **text prompt**
1. Provide a **save path** for the generated video

The CLI will send the request to the OpenAI Video API, display a progress bar, and save the finished video once the generation is complete.

## 🧱 Project Structure

```plain
Sora2VideoCLI/
├── Extensions/
│   └── ClientResultExtensions.cs
├── Models/
│   └── VideoResponse.cs
├── Services/
│   └── ConsoleService.cs
├── Program.cs
└── README.md
```

## ⚡ API Reference

- **POST** [https://api.openai.com/v1/videos](https://api.openai.com/v1/videos) — Create a new video
- **GET** [https://api.openai.com/v1/videos/{id}](https://api.openai.com/v1/videos/{id}) — Check generation status
- **GET** [https://api.openai.com/v1/videos/{id}/content](https://api.openai.com/v1/videos/{id}/content) — Download generated video

## ✍️ Blog Post

If you are more interested into details, please see the following posts on [medium.com](https://medium.com/@tsjdevapps) or in my [personal blog](https://www.tsjdev-apps.de/):

- [Create AI videos with Sora-2 using .NET](https://medium.com/medialesson/create-ai-videos-with-sora-2-using-net-7fe49b23a02d)

## 💬 Contributing

Pull requests are welcome!

If you find a bug or want to suggest an enhancement, please open an issue first to discuss your idea.

