import json, urllib.request, urllib.error, time
base='http://localhost:8080'
def call(path,method='GET',data=None,expected=200):
    req=urllib.request.Request(base+path,data=None if data is None else json.dumps(data).encode(),headers={'Content-Type':'application/json'},method=method)
    try:
        with urllib.request.urlopen(req,timeout=5) as res: status,body=res.status,res.read()
    except urllib.error.HTTPError as e: status,body=e.code,e.read()
    assert status==expected,(status,body)
    return json.loads(body) if body else None
for i in range(60):
    try: call('/health'); break
    except (OSError,AssertionError): time.sleep(2)
else: raise RuntimeError('API not ready')
o=call('/api/orders','POST',{'product':'Tea','quantity':2,'unitPrice':3.5},201)
assert o['total']==7
path='/api/orders/'+o['id']
call(path)
call(path+'/status','PUT',{'status':'Completed'})
call(path+'/status','PUT',{'status':'Cancelled'},409)
call('/api/orders','POST',{'product':'Tea','quantity':0,'unitPrice':3},400)
print('Smoke checks passed')
