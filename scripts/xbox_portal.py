"""Small Device Portal client. Never changes authentication, installs certificates,
uninstalls packages, or touches another application's files. Credentials/cookies
stay in memory. Local device certificate trust applies only to this connection.
"""
import argparse, base64, hashlib, http.cookiejar, json, ssl, time, urllib.request, urllib.parse, uuid
from pathlib import Path

IDENTITY = 'PaperclipsXbox.Validation'
class Portal:
    def __init__(self, host, port=11443):
        self.base=f'https://{host}:{port}'
        cert=ssl.get_server_certificate((host,port),timeout=10)
        self.fingerprint=hashlib.sha256(ssl.PEM_cert_to_DER_cert(cert)).hexdigest()
        context=ssl.create_default_context(cadata=cert)
        context.check_hostname=False  # Console supplies a local self-signed identity.
        self.cookies=http.cookiejar.CookieJar()
        self.opener=urllib.request.build_opener(urllib.request.HTTPSHandler(context=context),urllib.request.HTTPCookieProcessor(self.cookies))
        self.request('/')
    def request(self, route, method='GET', data=None, headers=None):
        headers=dict(headers or {})
        if method!='GET':
            token=next((c.value for c in self.cookies if c.name=='CSRF-Token'),None)
            if token: headers['X-CSRF-Token']=token
            if data is None: data=b''
        with self.opener.open(urllib.request.Request(self.base+route,data=data,method=method,headers=headers),timeout=60) as response:
            return response.status,response.read()
    def get(self, route):
        status,data=self.request(route)
        return json.loads(data) if data else {'http_status':status}
    def installed(self):
        packages=self.get('/api/app/packagemanager/packages').get('InstalledPackages',[])
        return [p for p in packages if p.get('PackageFullName','').startswith(IDENTITY+'_')]
    def app(self, action, package):
        if action=='launch':
            return self.request('/api/taskmanager/app?'+urllib.parse.urlencode({'appid':base64.b64encode(package['PackageRelativeId'].encode()).decode()}),'POST')
        encoded=base64.b64encode(package['PackageFullName'].encode()).decode()
        if action=='close':return self.request('/api/taskmanager/app?'+urllib.parse.urlencode({'package':encoded}),'DELETE')
        return self.request('/api/taskmanager/app/state?'+urllib.parse.urlencode({'package':encoded,'state':action}),'POST')
    def file(self, package, name):
        query={'knownfolderid':'LocalAppData','packagefullname':package['PackageFullName'],'path':'\\LocalState','filename':name}
        return self.request('/api/filesystem/apps/file?'+urllib.parse.urlencode(query))[1]
    def request_scene(self, package, scene):
        if scene not in ['direct-start','direct-start-fr','direct-auto','direct-workshop','direct-workshop-fr','direct-controls','small','medium','endgame','opening','opening-fr','workbench','workbench-fr','medium-fr','workshop','workshop-fr','technology','technology-fr','active-work','active-work-fr','customers','customers-fr','medium-docked','medium-low','medium-opaque','desktop-controls','plans','plans-fr','diagnosis','diagnosis-fr','people','people-fr','staff-policy','staff-policy-fr','repair-policy','operations-controls','advice','advice-fr','erosion','ending-controls','exceptions','persistence-write','persistence-reopen']:raise ValueError('Unknown validation scene')
        boundary='ascent-'+uuid.uuid4().hex
        name='ascent-validation-request.txt'
        data=(f'--{boundary}\r\nContent-Disposition: form-data; name="{name}"; filename="{name}"\r\nContent-Type: text/plain\r\n\r\n{scene}\r\n--{boundary}--\r\n').encode()
        query={'knownfolderid':'LocalAppData','packagefullname':package['PackageFullName'],'path':'\\LocalState','extract':'false'}
        return self.request('/api/filesystem/apps/file?'+urllib.parse.urlencode(query),'POST',data,{'Content-Type':f'multipart/form-data; boundary={boundary}'})
    def install(self, path, dependencies):
        boundary='ascent-'+uuid.uuid4().hex
        body=bytearray()
        for file in [Path(path)]+sorted(Path(dependencies).glob('*.appx')):
            body.extend((f'--{boundary}\r\nContent-Disposition: form-data; name="{file.name}"; filename="{file.name}"\r\nContent-Type: application/octet-stream\r\n\r\n').encode())
            body.extend(file.read_bytes());body.extend(b'\r\n')
        body.extend(f'--{boundary}--\r\n'.encode())
        status,data=self.request('/api/app/packagemanager/package?'+urllib.parse.urlencode({'package':Path(path).name}),'POST',bytes(body),{'Content-Type':f'multipart/form-data; boundary={boundary}'})
        return {'http_status':status,'response':data.decode(errors='replace')}

def main():
    parser=argparse.ArgumentParser()
    parser.add_argument('--host',required=True)
    parser.add_argument('action',choices=['inspect','launch','suspend','resume','close','install','installation-state'])
    parser.add_argument('--package');parser.add_argument('--dependencies')
    args=parser.parse_args();p=Portal(args.host)
    if args.action=='inspect':print(json.dumps(p.installed(),indent=2))
    elif args.action=='install':
        if not args.package or not args.dependencies:parser.error('install requires --package and --dependencies')
        print(json.dumps(p.install(args.package,args.dependencies),indent=2))
    elif args.action=='installation-state':print(json.dumps(p.get('/api/app/packagemanager/state'),indent=2))
    else:
        matches=p.installed()
        if len(matches)!=1:raise RuntimeError('Expected one matching application registration; no changes made')
        status,data=p.app(args.action,matches[0]);print(status,data.decode(errors='replace'))
if __name__=='__main__':main()
