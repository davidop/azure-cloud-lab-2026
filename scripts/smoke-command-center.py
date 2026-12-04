"""End-to-end integration: actual AppHost + Vite + Slidev + shared Playwright."""
import json
from pathlib import Path
import time
import urllib.request
import urllib.error

base="http://127.0.0.1:5090"
def get(url, timeout=10):
    with urllib.request.urlopen(url,timeout=timeout) as response:
        return response.status, response.read()
def poll(fn, seconds):
    end=time.monotonic()+seconds
    last=None
    while time.monotonic()<end:
        try:
            result=fn()
            if result: return result
        except (OSError,ValueError,AssertionError) as error: last=error
        time.sleep(2)
    raise RuntimeError(f"Timed out: {last}")

def readiness():
    _,body=get(base+"/api/resources")
    resources={x["name"]:x for x in json.loads(body)["resources"]}
    assert set(resources)=={"gsd","speckit","slides","api","protocols","omniroute","ollama"}
    for name in ("gsd","speckit","slides","api","protocols"):
        assert resources[name]["status"]=="reachable", (name,resources[name]["status"])
    return resources

resources=poll(readiness,150)
print('Resource probes:', json.dumps(resources))
assert resources['omniroute']['url']=='http://localhost:20128'
assert resources['ollama']['url']=='http://localhost:11434'
# External health is observational, not a requirement for offline readiness.
for asset in ('banner.jpeg','feedback-code.png'):
    original=Path(__file__).resolve().parents[1]/'presentation'/'azure-cloud-lab'/'public'/'sessionize'/asset
    served=get(resources['slides']['url']+'/sessionize/'+asset)[1]
    assert served==original.read_bytes(), f"Local slide asset differs from committed original: {asset}"
print("Official banner and QR served byte-for-byte.")
assert get(base)[0]==200
assert b"SDD Comparison Lab" in get(base)[1]
assert json.loads(get(resources["api"]["url"]+"/health")[1])["mode"]=="offline"
assert json.loads(get(resources["api"]["url"]+"/health")[1])["protocolsEnabled"] is True
request=urllib.request.Request(resources["api"]["url"]+"/api/propose",data=json.dumps({"requirement":"Synthetic Command Center acceptance"}).encode(),headers={"Content-Type":"application/json"})
with urllib.request.urlopen(request,timeout=30) as response:
    result=json.load(response)
assert result["mode"]=="offline"
assert [s["role"] for s in result["steps"]]==["planner","executor","reviewer"]
assert result["protocols"]["mcpCriteria"] and result["protocols"]["a2aReview"]
assert result["traceId"]
# Cross-origin requests must not start a child process.
try:
    urllib.request.urlopen(urllib.request.Request(base+"/api/comparison",method="POST",headers={"Origin":"http://example.invalid","X-ACL-Demo":"compare"}),timeout=10)
    raise AssertionError("Cross-origin request accepted")
except urllib.error.HTTPError as error:
    assert error.code==403
with urllib.request.urlopen(urllib.request.Request(base+"/api/comparison",method="POST",headers={"Origin":base,"X-ACL-Demo":"compare"}),timeout=10) as response:
    assert response.status==202

def complete():
    state=json.loads(get(base+"/api/comparison")[1])
    return state if state["status"] in ("finished","error") else None
state=poll(complete,400)
print(json.dumps(state,indent=2))
assert state["status"]=="finished"
assert len(state["results"])==2 and all(x["status"]=="passed" and x["passed"]>=9 for x in state["results"])
print("Actual AppHost, both Vite implementations, Slidev, offline API, MCP/A2A and shared Chromium tests verified. No model inference.")
