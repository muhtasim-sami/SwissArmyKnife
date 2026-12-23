import json
from mitmproxy import http, ctx

class SecurityAuditAddon:
    def __init__(self):
        self.interesting_keywords = ["password", "token", "secret", "admin", "eyJ"]

    def request(self, flow: http.HTTPFlow) -> None:
        # 1. Auto-inject custom headers (like Burp Match & Replace)
        if "example.com" in flow.request.pretty_host:
            flow.request.headers["X-Audit-Test"] = "1"

        # 2. Highlight requests containing sensitive keywords
        body = flow.request.get_text(strict=False) or ""
        if any(k in body.lower() for k in self.interesting_keywords):
            flow.marked = ":key:"  # Adds a visual marker in the TUI
            ctx.log.warn(f"[SENSITIVE REQ] {flow.request.method} {flow.request.pretty_url}")

    def response(self, flow: http.HTTPFlow) -> None:
        # 3. Passive check for missing security headers on HTML responses
        content_type = flow.response.headers.get("content-type", "")
        if "text/html" in content_type:
            missing = []
            for h in ["Content-Security-Policy", "X-Frame-Options", "Strict-Transport-Security"]:
                if h not in flow.response.headers:
                    missing.append(h)
            if missing:
                ctx.log.info(f"[MISSING HEADERS] {flow.request.pretty_url} -> {', '.join(missing)}")

        # 4. Auto-prettify minified JSON responses for easier reading in TUI
        if "application/json" in content_type:
            try:
                parsed = json.loads(flow.response.get_text())
                flow.response.set_text(json.dumps(parsed, indent=2))
            except Exception:
                pass

addons = [SecurityAuditAddon()]

