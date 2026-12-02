import json, time, urllib.request, urllib.error
base = "http://127.0.0.1:5080"
for _ in range(60):
    try:
        with urllib.request.urlopen(base+"/health", timeout=2) as r:
            assert json.load(r)["routingProfile"] == "zero-cost"
        break
    except OSError:
        time.sleep(1)
else:
    raise RuntimeError("API did not start")
req = urllib.request.Request(base+"/api/propose", data=json.dumps({"requirement":"Synthetic CI exercise"}).encode(),headers={"Content-Type":"application/json"},method="POST")
with urllib.request.urlopen(req,timeout=60) as r:
    result=json.load(r)
assert result["mode"]=="live"
assert [s["requestedModel"] for s in result["steps"]]==["acl-zero-planner","acl-zero-executor","acl-zero-reviewer"]
assert all("MOCK ONLY" in s["output"] for s in result["steps"])
print("MAF OpenAI-compatible request/response tested against loopback mock only.")
