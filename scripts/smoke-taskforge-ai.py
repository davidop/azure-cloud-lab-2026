import json
import os
import urllib.request
import urllib.error
import time

base = "http://127.0.0.1:5080"
for _ in range(60):
    try:
        with urllib.request.urlopen(base + "/health", timeout=2) as r:
            assert json.load(r)["mode"] == "offline"
        break
    except (OSError, urllib.error.URLError):
        time.sleep(1)
else:
    raise RuntimeError("API did not start")

def propose(requirement):
    req = urllib.request.Request(base + "/api/propose", data=json.dumps({"requirement": requirement}).encode(), headers={"Content-Type": "application/json"}, method="POST")
    try:
        with urllib.request.urlopen(req, timeout=15) as r:
            return r.status, json.load(r)
    except urllib.error.HTTPError as e:
        return e.code, json.load(e)

status, response = propose("Organizar una entrega .NET")
assert status == 200 and response["mode"] == "offline"
assert [s["role"] for s in response["steps"]] == ["planner", "executor", "reviewer"]
assert all(s["requestedModel"] == "none" and s["output"] for s in response["steps"])
if os.environ.get("EXPECT_PROTOCOLS") == "1":
    assert "AI-02" in response["protocols"]["mcpCriteria"]
    assert "A2A policy review:" in response["protocols"]["a2aReview"]
    with urllib.request.urlopen("http://127.0.0.1:5081/.well-known/agent-card.json", timeout=5) as r:
        assert json.load(r)["name"] == "TaskForge Policy Reviewer"
    print("MCP tool and A2A policy responder exercised over loopback HTTP.")
else:
    assert response["protocols"]["mcpCriteria"] is None
    assert response["protocols"]["a2aReview"] is None
assert propose(" ")[0] == 400
assert propose("x" * 501)[0] == 400
print("Offline API smoke tests passed; not live inference evidence.")
