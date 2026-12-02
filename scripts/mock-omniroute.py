"""Loopback-only OpenAI-compatible test double. No upstream network calls."""
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

ALIASES = {"acl-zero-planner", "acl-zero-executor", "acl-zero-reviewer"}

class Handler(BaseHTTPRequestHandler):
    def do_POST(self):
        size = int(self.headers.get("Content-Length", "0"))
        body = json.loads(self.rfile.read(size))
        model = body.get("model")
        if self.path != "/v1/chat/completions" or model not in ALIASES:
            self.send_error(400)
            return
        response = {"id":"chatcmpl-test","object":"chat.completion","created":1,"model":model,"choices":[{"index":0,"message":{"role":"assistant","content":"MOCK ONLY: " + model},"finish_reason":"stop"}],"usage":{"prompt_tokens":1,"completion_tokens":1,"total_tokens":2}}
        data = json.dumps(response).encode()
        self.send_response(200)
        self.send_header("Content-Type","application/json")
        self.send_header("Content-Length",str(len(data)))
        self.end_headers()
        self.wfile.write(data)

ThreadingHTTPServer(("127.0.0.1",20128), Handler).serve_forever()
