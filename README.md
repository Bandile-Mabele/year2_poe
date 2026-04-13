# poe_chatbot
# 🛡️ CyberGPT Chatbot

A C# console-based cybersecurity awareness chatbot that educates users on common cyber threats and safe online practices through interactive conversation.

---

## 📋 Table of Contents

- [About](#about)
- [Features](#features)
- [Getting Started](#getting-started)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Usage](#usage)
- [Project Structure](#project-structure)
- [Topics Covered](#topics-covered)
- [Contributing](#contributing)
- [License](#license)

---

## About

CyberGPT is a keyword-driven chatbot built in C# (.NET Framework) designed to help users learn about cybersecurity threats and best practices. It greets users by name, plays a welcome voice note, and responds to a wide range of cybersecurity-related queries directly in the console.

---

## ✨ Features

- 🎨 ASCII art logo generated from an image file
- 🔊 Welcome voice note on startup
- 👤 Personalised greeting using the user's name
- 💬 Keyword-based response system for cybersecurity topics
- 🎨 Colour-coded console output for readability
- 🔒 Covers topics from phishing to encryption and beyond

---

## 🚀 Getting Started

### Prerequisites

- [Visual Studio 2019 or later](https://visualstudio.microsoft.com/)
- .NET Framework 4.7.2 or later
- Windows OS (required for `System.Media.SoundPlayer` and `System.Drawing`)

### Installation

1. **Clone the repository**

2. **Open the solution**
   - Open `poe_chatbot.sln` in Visual Studio

3. **Add required assets**
   - Place `chatbot_logo.png` in the project root directory
   - Place `welcome_voicenote.wav` in the project root directory
   - In Visual Studio, set both files to **Copy to Output Directory → Copy Always**

4. **Build and run**
   - Press `F5` or click **Debug → Start Debugging**

---

## 💻 Usage

Once launched, the chatbot will:

1. Display the ASCII art logo
2. Play a welcome voice note
3. Ask for your name
4. Begin a chat session

**Example interaction:**
```
CYBERGPT: Hello, please enter your name.
User: Alex
CYBERGPT: Hey Alex, how can I assist you on your cyber security queries? ^o^

Alex:
What is phishing?

AIBot: Phishing is a cyberattack where scammers impersonate trusted entities via
email, text, or phone to trick you into revealing sensitive information...

Alex:
exit

AIBot: Bye...
```

Type `exit` at any time to end the session.

---

## 📁 Project Structure

```
poe_chatbot/
│
├── Program.cs              # Entry point, initialises all classes
├── chatbot_logo.cs         # Renders ASCII art logo from image
├── welcome_voicenote.cs    # Plays WAV greeting on startup
├── greet_and_name.cs       # Handles user greeting and name input
├── chatfield.cs            # Core chat logic and keyword matching
│
├── chatbot_logo.png        # Logo image (add to project root)
├── welcome_voicenote.wav   # Welcome audio (add to project root)
│
└── poe_chatbot.sln         # Visual Studio solution file
```

---

## 🔐 Topics Covered

| Category | Keywords |
|---|---|
| Passwords & Auth | `password`, `2fa`, `mfa`, `credential` |
| Malware | `malware`, `ransomware`, `virus`, `trojan`, `spyware`, `keylogger`, `worm` |
| Social Engineering | `phishing`, `smishing`, `vishing`, `pretexting` |
| Network Security | `vpn`, `firewall`, `ddos`, `mitm`, `sql injection`, `xss` |
| Data & Privacy | `encryption`, `data breach`, `privacy`, `cookie` |
| Safe Practices | `update`, `backup`, `antivirus`, `wifi`, `download` |

---

## 🤝 Contributing

Contributions are welcome! To contribute:

1. Fork the repository
2. Create a new branch (`git checkout -b feature/new-topic`)
3. Add your changes
4. Commit your changes (`git commit -m 'Add responses for new topic'`)
5. Push to the branch (`git push origin feature/new-topic`)
6. Open a Pull Request

---

## 📄 License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.

---

> Built as part of a Programming of Entrances (POE) project.
