# Cloudflare DNS & CDN Setup

Configure DNS and CDN for `khouding.tszuk.co.za` via Cloudflare.

## Prerequisites

- Domain registered at GoDaddy: `khouding.tszuk.co.za`
- Cloudflare account created at https://dash.cloudflare.com
- Fly.io app deployed to `khouding` (get endpoint from `flyctl info khouding`)

## Step 1: Add Domain to Cloudflare

1. Log in to Cloudflare dashboard
2. Click "Add a site"
3. Enter domain: `khouding.tszuk.co.za`
4. Select Free plan
5. Click "Continue"
6. Cloudflare displays 2 nameservers (e.g., `ns1.cloudflare.com`, `ns2.cloudflare.com`)
7. Copy these nameserver addresses

## Step 2: Update GoDaddy Nameservers

1. Log in to GoDaddy
2. Go to "Domains" > select `khouding.tszuk.co.za`
3. Find "Nameservers" section
4. Click "Change Nameservers"
5. Replace with Cloudflare's nameservers from Step 1
6. Save

**Propagation time:** 24-48 hours (usually faster)

## Step 3: Create DNS Record in Cloudflare

After nameservers update (you'll see a notification in Cloudflare):

1. In Cloudflare dashboard, go to DNS Records
2. Click "Add record"
3. Set up CNAME record:
   - **Type:** CNAME
   - **Name:** `khouding` (or leave blank for root)
   - **Target:** `khouding.fly.dev` (replace with your actual Fly.io app endpoint)
   - **TTL:** Auto
   - **Proxy status:** Proxied (orange cloud)
4. Click "Save"

## Step 4: SSL/TLS Configuration

1. In Cloudflare dashboard, go to SSL/TLS
2. Click "Overview"
3. Set encryption mode to **Full (strict)**
   - This requires your origin server (Fly.io) to have a valid SSL certificate
   - Fly.io provides this automatically
4. Wait for SSL certificate to be issued (usually 15 minutes)

## Step 5: Performance & Caching

1. Go to Caching tab
2. Set "Cache level" to "Cache everything"
3. Set "Browser cache expiration" to "1 year"
4. Go to "Rules" > "Page Rules"
5. Create rule:
   - **URL:** `khouding.tszuk.co.za/*`
   - **Cache level:** Cache everything
   - **Browser cache expiration:** 1 year

## Step 6: Security Settings

1. Go to Security > Overview
2. Set "Security level" to "Medium" or "High"
3. Go to Security > DDoS Protection
4. Enable "DDoS Protection"
5. Go to Security > WAF
6. Enable Cloudflare Managed Ruleset (optional for alpha)

## Step 7: Performance & Optimization

1. Go to Speed > Optimization
2. Enable:
   - Auto Minify (HTML, CSS, JavaScript)
   - Early Hints (Experimental)
   - Polish (optional, requires paid plan)
   - Rocket Loader (optional)

## Step 8: Verification

After DNS propagates (24-48 hours):

```bash
# Check DNS resolution
nslookup khouding.tszuk.co.za

# Should show Cloudflare IP address
```

Visit `https://khouding.tszuk.co.za` and verify:
- Green HTTPS lock appears
- Site loads from Fly.io backend
- Cloudflare serves cached assets

## Troubleshooting

### DNS not resolving
- Wait 24-48 hours for nameserver propagation
- Verify nameservers in GoDaddy match Cloudflare's
- Check Cloudflare dashboard for pending verification

### SSL certificate error
- Ensure Fly.io app is running and healthy
- Check that CNAME points to correct Fly.io endpoint
- Wait 15 minutes for certificate to be issued

### Site returns 502 error
- Verify Fly.io app is running: `flyctl status`
- Check logs: `flyctl logs`
- Ensure database connection is working

## DNS Records Checklist

- [ ] Nameservers changed in GoDaddy to Cloudflare
- [ ] CNAME record created: `khouding` → `khouding.fly.dev`
- [ ] SSL/TLS set to "Full (strict)"
- [ ] Cache level set to "Cache everything"
- [ ] DNS propagated (verify with nslookup)
- [ ] HTTPS working (green lock)
- [ ] Site responding from Fly.io
