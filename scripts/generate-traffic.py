import subprocess,sys,time
for i in range(20):
    subprocess.run([sys.executable,'scripts/smoke.py'],check=True)
    time.sleep(1)
