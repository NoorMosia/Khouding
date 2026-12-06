# Build Phase 5: Deployment to Production

## Overview

Deploy khouding platform to production using Cloudflare (CDN) + Fly.io (backend) with Neon PostgreSQL.

## Deployment Architecture

```
Domain: khouding.tszuk.co.za (GoDaddy via Cloudflare)
              ↓
        Cloudflare CDN
        (edge caching, DDoS protection, SSL)
              ↓
            Fly.io
        (backend + frontend)
        (.NET 10 container)
              ↓
        Neon PostgreSQL
        (hosted database, automatic backups)
```

## Infrastructure Components

### 1. Frontend
- Built React app embedded in backend
- Served as static files from .NET
- Cloudflare caches all CSS/JS/images
- Zero separate deployment needed

### 2. Backend
- .NET 10 (net10.0 target framework)
- Containerized with Docker
- Deployed to Fly.io
- Global distribution across regions

### 3. Database
- Neon PostgreSQL (hosted)
- Automatic daily backups (7-day retention)
- Connection pooling via Neon proxy
- Zero management needed

### 4. Services
- OnlineCompiler.io (code execution via API)
- Resend (email verification)
- GitHub OAuth (login)
- Cloudflare (DNS, CDN, SSL)

## Configuration Details

### Domain & DNS
- **Domain:** khouding.tszuk.co.za
- **Registrar:** GoDaddy
- **DNS:** Cloudflare nameservers
- **Target:** Fly.io application endpoint

### Environment Variables
```
# Database
DATABASE_URL=postgresql://...@...neon.tech/...

# Execution
Execution__Mode=onlinecompiler
Execution__OnlineCompilerApiKey=your_key

# Email
Resend__ApiKey=your_key

# OAuth
GitHub__ClientId=your_id
GitHub__ClientSecret=your_secret

# ASPNET
ASPNETCORE_ENVIRONMENT=Production
```

### .NET Version
- **Current:** .NET 10 (latest stable)
- **Target Framework:** net10.0
- **Nullable:** enabled
- **Implicit Usings:** enabled

## Deployment Tasks (New Session)

### Phase 5A: Containerization
- [ ] Create `Dockerfile` for .NET 10
  - Multi-stage build (build + runtime)
  - Optimized for Fly.io
  - Alpine or debian-slim base

- [ ] Test Docker build locally
  - `docker build -t khouding:latest .`
  - `docker run -p 5050:8080 khouding:latest`

### Phase 5B: Fly Configuration
- [ ] Create `fly.toml` configuration
  - App name: khouding
  - Region: Primary (closest to users)
  - Port: 8080
  - Env variables secret management

- [ ] Create `Dockerfile.fly` variant (if needed)
  - Multi-region deployment
  - Health checks
  - Scaling configuration

### Phase 5C: Frontend Integration
- [ ] Update build process
  - `npm run build` → creates dist/
  - Copy dist/ into backend wwwroot/
  - Backend serves index.html for SPA routing

- [ ] Configure backend static file serving
  - UseStaticFiles() middleware
  - SPA fallback routing
  - Gzip compression

### Phase 5D: DNS & Cloudflare
- [ ] Update GoDaddy nameservers
  - Point to Cloudflare nameservers
  - Delete old DNS records

- [ ] Configure Cloudflare
  - Add khouding.tszuk.co.za
  - CNAME → Fly.io endpoint
  - Enable caching (cache everything)
  - SSL/TLS → Full (strict)
  - Auto-minify JS/CSS/HTML

- [ ] Test DNS propagation
  - `nslookup khouding.tszuk.co.za`
  - Verify Cloudflare IP

### Phase 5E: Fly.io Deployment
- [ ] Install Fly CLI
  - `curl -L https://fly.io/install.sh | sh`
  - `flyctl auth login`

- [ ] Create Fly app
  - `flyctl app create khouding`
  - Set secrets (env variables)
  - Configure health check

- [ ] Deploy first version
  - `flyctl deploy`
  - Monitor logs: `flyctl logs`
  - Test health endpoint: `/health`

- [ ] Configure scaling (optional for alpha)
  - Min instances: 1
  - Max instances: 3
  - CPU/memory allocation

### Phase 5F: Testing & Validation
- [ ] Test production deployment
  - [ ] User signup works
  - [ ] OAuth login works
  - [ ] Course navigation responsive
  - [ ] Code execution works via OnlineCompiler
  - [ ] Run button shows output
  - [ ] Submit button grades correctly
  - [ ] Email verification sends
  - [ ] Certificates download

- [ ] Performance validation
  - [ ] Page load <2s (Cloudflare caching)
  - [ ] API response <500ms
  - [ ] Code execution <6s (OnlineCompiler latency)
  - [ ] Database queries <100ms

- [ ] Security checks
  - [ ] HTTPS works (Cloudflare SSL)
  - [ ] Headers set (security, CORS)
  - [ ] Secrets not in logs
  - [ ] Rate limiting on auth endpoints

### Phase 5G: Monitoring & Backups
- [ ] Set up monitoring
  - Fly.io dashboard metrics
  - Error logging (Sentry optional)
  - Uptime monitoring (optional)

- [ ] Verify backups
  - Neon automatic backups enabled
  - Test restore procedure
  - Document backup process

- [ ] Set up alerts (optional for alpha)
  - Slack notifications
  - Error thresholds
  - Deployment webhooks

## Deployment Checklist

**Pre-deployment:**
- [ ] All features tested locally
- [ ] Environment variables documented
- [ ] Secrets stored securely
- [ ] Database migrations ready

**Deployment:**
- [ ] Docker image builds successfully
- [ ] fly.toml configured
- [ ] Cloudflare DNS pointing to Fly
- [ ] SSL certificate active

**Post-deployment:**
- [ ] Health checks passing
- [ ] All endpoints responding
- [ ] Database connected
- [ ] External services working
- [ ] Logs clean (no errors)

**Validation:**
- [ ] User flow end-to-end
- [ ] Performance acceptable
- [ ] No data loss
- [ ] Backups working

## Rollback Plan

**If deployment fails:**
1. Check Fly logs: `flyctl logs`
2. Redeploy previous version: `flyctl releases`
3. Verify health checks: `flyctl status`
4. Check Neon connection
5. Verify Cloudflare DNS

**If database issue:**
1. Check Neon status page
2. Verify connection string
3. Check firewall rules
4. Restore from backup if needed

## Success Criteria for Phase 5

Alpha deployment is successful when:
- ✅ Domain resolves to production
- ✅ HTTPS works (green lock)
- ✅ All features functional in production
- ✅ Performance acceptable (<2s page load)
- ✅ Backups verified
- ✅ Logging working
- ✅ Ready for user testing

## Notes

- **Speed optimization:** Cloudflare edge caching handles most of static asset delivery
- **.NET 10:** Latest stable, good for production
- **Neon backups:** Automatic, no action needed for alpha
- **OnlineCompiler.io:** Free tier sufficient for alpha (50 req/day)
- **Single deployment:** Backend + frontend together = simpler operations

## Next Session

Begin with Phase 5A (Containerization):
1. Create Dockerfile
2. Test locally
3. Push to Fly.io

Then proceed through phases B-G in order.
