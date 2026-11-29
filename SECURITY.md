# Security Policy

## Supported Versions

Use this table to get the latest supported version with security updates.

| Version | Supported |
|---------|-----------|
| 1.x     | white_check_mark |
| < 1.0   | x|

## Reporting Vulnerabilities

If you discover a security vulnerability in this project, please report it responsibly by:

1. **Email**: codelab.italia@gmail.com
2. **GitHub Issues**: Use the "security" label for vulnerability reports

### Preferred Reporting Method

Please report security issues directly via email rather than through public GitHub issues. This allows us to address vulnerabilities discreetly before they are publicly disclosed.

### What to Include

When reporting a security vulnerability, please include:

- Type of vulnerability
- Location within the codebase (file paths, line numbers)
- Steps to reproduce
- Potential impact
- Your suggested fix (optional but appreciated)

### Response Timeline

- **Initial Response**: Within 48 hours of receipt
- **Triage**: Initial assessment within 7 days
- **Fix ETA**: Estimated patch timeline provided within 14 days
- **Public Disclosure**: Coordinated disclosure once a fix is available

### Security Best Practices

This project follows these security practices:

- **Minimal Dependencies**: Only Raylib-cs as external dependency
- **No External APIs**: Game runs locally without network calls
- **Safe Input Handling**: All user input validated and sanitized
- **No Code Execution**: No eval or dynamic code execution
- **Secure Defaults**: Muted audio by default, safe exit key configuration

### Current Known Issues

No security vulnerabilities have been reported to date.

### Security Updates

When security fixes are released, they will be:
1. Tagged with a new version in the Git repository
2. Documented in the CHANGELOG (if created)
3. Available via `dotnet update` for NuGet packages (none currently)

### Disclosure Policy

- Security issues will be kept confidential until a fix is available
- Credit will be given to researchers who report issues (unless anonymity is requested)
- Public disclosure will coordinate with the reporter's preferences
- Emergency fixes will be prioritized and released as soon as possible

### Further Information

For more information on our security practices, contact us at codelab.italia@gmail.com