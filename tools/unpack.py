"""Unpacks the downloaded pegasus zip (and the zip inside it) safely: plain file names only, size limits, never overwrites, runs nothing."""
import io, os, sys, zipfile
src, out = sys.argv[1], os.path.abspath(sys.argv[2])
OK = {".blend", ".jpeg", ".jpg", ".png", ".zip", ".fbx", ".txt"}

def unpack(z, where, depth=0):
    assert depth < 3 and sum(i.file_size for i in z.infolist()) < 100_000_000, "too big or too deep"
    for i in z.infolist():
        if i.is_dir(): continue
        name = os.path.basename(i.filename.replace("\\", "/")); ext = os.path.splitext(name)[1].lower()
        if not name or ext not in OK:
            print("SKIPPED", i.filename); continue
        data = z.read(i)
        if ext == ".zip":
            unpack(zipfile.ZipFile(io.BytesIO(data)), where, depth + 1); continue
        p = os.path.join(where, name)
        assert os.path.dirname(os.path.abspath(p)) == where and not os.path.exists(p), p
        with open(p, "wb") as f: f.write(data)
        print(len(data), name)

unpack(zipfile.ZipFile(src), out)
