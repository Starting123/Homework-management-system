# Flutter Web HTTPS Setup Guide

This guide explains how to run your Flutter web project with HTTPS for secure development.

## Prerequisites

1. **Node.js** - Download from [nodejs.org](https://nodejs.org/)
2. **Flutter** - Make sure Flutter is installed and configured
3. **OpenSSL** - For generating SSL certificates (optional, see alternatives below)

## Method 1: Quick Setup (Recommended)

### Step 1: Run the Setup Script
```bash
# Navigate to your mobile directory
cd mobile

# Run the setup script
setup_https.bat
```

This script will:
- Install required npm dependencies
- Generate self-signed SSL certificates
- Build your Flutter web project

### Step 2: Start the HTTPS Server
```bash
# Run the HTTPS server
run_https.bat
```

Or manually:
```bash
npm start
```

### Step 3: Access Your App
Open your browser and go to: **https://localhost:8443**

**Note**: You'll see a security warning because we're using a self-signed certificate. Click "Advanced" and "Proceed to localhost" to continue.

## Method 2: Manual Setup

### Step 1: Install Dependencies
```bash
npm install
```

### Step 2: Generate SSL Certificates
```bash
# Create SSL directory
mkdir ssl

# Generate self-signed certificate
openssl req -x509 -newkey rsa:4096 -keyout ssl/key.pem -out ssl/cert.pem -days 365 -nodes -subj "/CN=localhost"
```

### Step 3: Build Flutter Web
```bash
flutter build web
```

### Step 4: Start Server
```bash
npm start
```

## Method 3: Using mkcert (Alternative to OpenSSL)

If you prefer using mkcert for better certificate handling:

### Install mkcert
```bash
# Using Chocolatey (Windows)
choco install mkcert

# Or download from: https://github.com/FiloSottile/mkcert/releases
```

### Generate Certificates
```bash
# Install local CA
mkcert -install

# Generate certificates for localhost
mkcert localhost 127.0.0.1 ::1
```

### Update Server Configuration
Edit `https_server.js` to use the mkcert certificates:
```javascript
const options = {
  key: fs.readFileSync('localhost+2-key.pem'),
  cert: fs.readFileSync('localhost+2.pem')
};
```

## Method 4: Flutter Built-in HTTPS (Development Only)

For quick development with HTTPS:

```bash
# Run Flutter web with HTTPS
flutter run -d web-server --web-port 8080 --web-hostname 0.0.0.0 --web-renderer html
```

Then access via: **https://localhost:8080**

## Troubleshooting

### Certificate Issues
- If you see certificate errors, try using mkcert instead of OpenSSL
- Make sure your browser trusts the certificate
- For Chrome, you might need to enable "Allow invalid certificates for resources loaded from localhost"

### Port Issues
- If port 8443 is in use, change the PORT in `https_server.js`
- Make sure no other services are using the same port

### Build Issues
- Run `flutter clean` before building
- Make sure all Flutter dependencies are up to date: `flutter pub get`

## Production Deployment

For production, you should:
1. Use a proper SSL certificate from a trusted CA
2. Configure your web server (nginx, Apache, etc.) with HTTPS
3. Set up proper security headers
4. Use environment variables for sensitive configuration

## Security Notes

- Self-signed certificates are for development only
- Never use self-signed certificates in production
- Always use HTTPS in production environments
- Consider implementing HSTS for additional security

## Files Created

- `https_server.js` - HTTPS server implementation
- `package.json` - Node.js dependencies
- `setup_https.bat` - Windows setup script
- `run_https.bat` - Windows run script
- `ssl/` - Directory for SSL certificates
- `flutter_https_config.dart` - Flutter HTTPS configuration
