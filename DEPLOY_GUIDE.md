# 🚀 PoliceMitraBlog — Free Hosting Deployment Guide

## मराठीत Step-by-Step मार्गदर्शन

---

## 📋 पूर्वतयारी (Prerequisites)

तुमच्या PC वर हे installed असायला हवे:
- **Git** → [https://git-scm.com/downloads](https://git-scm.com/downloads)
- **GitHub Account** → [https://github.com](https://github.com)
- **Render Account** → [https://render.com](https://render.com) (GitHub ने sign up करा)

---

## भाग 1️⃣ — GitHub वर Project Push करा

### Step 1: Git Initialize करा

Visual Studio Terminal (किंवा PowerShell) उघडा आणि project root folder मध्ये जा:

```powershell
cd C:\Users\yadny\source\repos\PoliceMitraBlog
```

Git initialize करा (जर आधीपासून नसेल):

```powershell
git init
git add .
git commit -m "Initial commit - PoliceMitraBlog with SQLite"
```

### Step 2: GitHub वर नवीन Repository तयार करा

1. [https://github.com/new](https://github.com/new) वर जा
2. **Repository name:** `PoliceMitraBlog`
3. **Public** निवडा (Free hosting साठी)
4. **"Create repository"** बटण दाबा
5. ⚠️ README, .gitignore, license **काहीही add करू नका** (आपल्याकडे आधीच आहे)

### Step 3: Code Push करा

GitHub वर repository तयार झाल्यानंतर हे commands चालवा:

```powershell
git remote add origin https://github.com/YOUR-USERNAME/PoliceMitraBlog.git
git branch -M main
git push -u origin main
```

> 🔑 **टीप:** `YOUR-USERNAME` च्या जागी तुमचे GitHub username टाका.
> पहिल्यांदा push करताना GitHub login popup येईल — sign in करा.

### ✅ Check: GitHub वर तुमचा code दिसतो का ते verify करा.

---

## भाग 2️⃣ — Render.com वर Deploy करा

### Step 1: Render वर Sign Up / Login

1. [https://render.com](https://render.com) वर जा
2. **"Get Started for Free"** दाबा
3. **"Continue with GitHub"** निवडा (सोपे!)
4. GitHub access allow करा

### Step 2: नवीन Web Service तयार करा

1. Render Dashboard वर **"New +"** बटण दाबा
2. **"Web Service"** निवडा
3. **"Build and deploy from a Git repository"** निवडा
4. **"Connect a repository"** → तुमचा `PoliceMitraBlog` repo निवडा
5. जर repo दिसत नसेल तर **"Configure account"** दाबा आणि repo access द्या

### Step 3: Service Settings भरा

| Setting | Value |
|---------|-------|
| **Name** | `policemitrablog` |
| **Region** | `Oregon (US West)` किंवा `Frankfurt (EU)` |
| **Branch** | `main` |
| **Runtime** | `Docker` |
| **Instance Type** | **Free** |

> ⚠️ **महत्त्वाचे:** Runtime मध्ये **"Docker"** निवडा! (.NET 10 preview साठी Docker लागतो)

### Step 4: Environment Variables सेट करा (ऐच्छिक)

Render Dashboard → तुमची Service → **"Environment"** tab:

| Key | Value | कधी लागेल |
|-----|-------|-----------|
| `ASPNETCORE_ENVIRONMENT` | `Production` | (आधीच Dockerfile मध्ये आहे) |
| `AdminUser__UserName` | `admin@policemitra.in` | Admin email बदलायचे असल्यास |
| `AdminUser__Password` | `YourStrongP@ss123` | ⚠️ **Production साठी बदला!** |
| `SmtpSettings__UserName` | `your-gmail@gmail.com` | Email पाठवायचे असल्यास |
| `SmtpSettings__Password` | `your-app-password` | Gmail App Password |

> 💡 **ASP.NET Core मध्ये `__` (double underscore) = `:` (colon)**
> म्हणजे `AdminUser__Password` = `AdminUser:Password` in appsettings.json

### Step 5: Deploy करा!

1. **"Create Web Service"** बटण दाबा
2. Render automatically build सुरू करेल
3. ⏳ **पहिल्या build ला 5-10 मिनिटे लागतात** (Docker image बनवतो)
4. Log window मध्ये progress दिसेल

---

## भाग 3️⃣ — Deploy झाल्यानंतर

### तुमचे URL मिळवा

Deploy successful झाल्यानंतर:
- Render Dashboard → तुमची Service → वर **URL दिसेल**
- Format: `https://policemitrablog.onrender.com`
- हे URL browser मध्ये उघडा! 🎉

### Admin Login करा

1. `https://policemitrablog.onrender.com/Account/Login` वर जा
2. Login credentials:
   - **Email:** `admin@policemitra.in`
   - **Password:** `Admin@1234` (किंवा env variable मध्ये बदललेला)

---

## भाग 4️⃣ — Common Problems & Solutions

### ❌ Problem 1: "Build failed"
**कारण:** Docker build error
**उपाय:**
- Render Dashboard → Logs tab तपासा
- बहुतेक NuGet restore error असतो — पुन्हा **"Manual Deploy"** → **"Deploy latest commit"** दाबा

### ❌ Problem 2: Site उघडते पण "502 Bad Gateway"
**कारण:** App start होण्यापूर्वी timeout
**उपाय:**
- Free plan वर first request slow असतो (cold start)
- 2-3 मिनिटे वाट पहा, पुन्हा refresh करा
- Logs मध्ये "Now listening on..." दिसले पाहिजे

### ❌ Problem 3: Login करता येत नाही / Cookie error
**कारण:** HTTPS proxy issue
**उपाय:** आपण ForwardedHeaders आधीच configure केले आहे ✅
जर तरीही problem आला तर Environment variable add करा:
```
ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
```

### ❌ Problem 4: Database reset होतो (data गायब)
**कारण:** Render Free tier चा disk persistent नाही
**उपाय:**
- Free plan वर प्रत्येक deploy नंतर data reset होतो (हे normal आहे)
- Data persist करायचे असल्यास → Render **Paid plan ($7/month)** घ्या
- किंवा → **Turso** (free SQLite cloud) वापरा (advanced)

### ❌ Problem 5: "15 minutes नंतर site बंद होतो"
**कारण:** Render Free plan → 15 min inactivity नंतर sleep
**उपाय:**
- हे normal आहे — पुढचा visitor आल्यावर 30-50 sec मध्ये wake होतो
- Auto-wake साठी: [https://cron-job.org](https://cron-job.org) वर free cron job तयार करा
  - URL: `https://policemitrablog.onrender.com/health`
  - Every: **14 minutes**

---

## भाग 5️⃣ — Code बदलल्यानंतर Update कसे करायचे?

```powershell
# 1. Code बदला
# 2. Commit करा
git add .
git commit -m "Updated blog features"

# 3. Push करा — Render automatically deploy करेल!
git push origin main
```

> Render मध्ये **Auto-Deploy** ON असतो — push केल्यानंतर 5-10 min मध्ये update live होतो!

---

## 📁 Project Structure (Deployment-Ready)

```
PoliceMitraBlog/
├── Dockerfile              ← Render Docker build
├── .dockerignore           ← Docker build exclude
├── .gitignore              ← Git exclude (db, keys)
├── PoliceMitraBlog/
│   ├── Program.cs          ← SQLite + ForwardedHeaders
│   ├── appsettings.json    ← Base config
│   ├── appsettings.Production.json  ← Production overrides
│   ├── Data/
│   │   ├── .gitkeep        ← Keeps folder in git
│   │   ├── blog.db         ← (runtime - auto created)
│   │   └── ApplicationDbContext.cs
│   ├── wwwroot/
│   │   ├── uploads/        ← User uploaded images
│   │   └── css/site.css
│   └── ...
```

---

## 🔒 Security Checklist (Deploy पूर्वी)

- [ ] `AdminUser:Password` बदला (Environment Variable मध्ये)
- [ ] `SmtpSettings:Password` — Gmail App Password वापरा
- [ ] `GoogleAnalytics:TrackingId` — real ID टाका किंवा काढा
- [ ] `SiteSettings:SiteUrl` — Render URL ने update करा

---

## 🎯 Quick Reference Commands

```powershell
# Git push (auto deploys)
git add . && git commit -m "update" && git push origin main

# Render manual deploy (Dashboard वरून)
# Dashboard → Service → Manual Deploy → Deploy latest commit

# Health check
curl https://policemitrablog.onrender.com/health
```

---

**🎉 तुमचा PoliceMitraBlog आता FREE मध्ये live आहे!**

Support: GitHub Issues वर प्रश्न विचारा.
