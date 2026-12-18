from pathlib import Path
from math import cos, sin, radians, sqrt
from PIL import Image, ImageDraw, ImageFont

font_path = Path("C:/Windows/Fonts/segoeui.ttf")
heading = ImageFont.truetype(str(font_path), 19)
label = ImageFont.truetype(str(font_path), 13)
root = Path(__file__).parent

def split_points(values, functions):
    return [tuple(transform(values[i:i+3]) for transform in functions)
            for i in range(0, len(values), 3)]

def thumb(draw, marks, title, labels, bounds, color, surface=None, projection=None):
    if surface:
        marks=[split_points(tri,projection[:2]) for tri in surface]
    x, y, width, height = bounds
    draw.rounded_rectangle((x+1, y+1, x+width-1, y+height-1),
                           9, outline="#c8d3df", fill="#ffffff")
    draw.text((x+12, y+7), title, font=label, fill="#152a42")
    if not marks:
        return
    points = [pt for chain in marks for pt in chain] + [pt for pt, _ in labels]
    u0, v0 = map(min, zip(*points))
    u1, v1 = map(max, zip(*points))
    scale = min((width-28)/max(u1-u0, 0.001), (height-46)/max(v1-v0, 0.001))
    def paper(u, v):
        return x+width/2+scale*(u-(u0+u1)/2), y+17+height/2-scale*(v-(v0+v1)/2)
    if surface:
        faces=sorted(zip(marks,surface),key=lambda f:sum(projection[2](f[1][k:k+3]) for k in (0,3,6)))
        for outline, triangle in faces:
            a,b,c=(triangle[j:j+3] for j in (0,3,6))
            v=[b[i]-a[i] for i in range(3)]
            w=[c[i]-a[i] for i in range(3)]
            normal=[v[1]*w[2]-v[2]*w[1],v[2]*w[0]-v[0]*w[2],v[0]*w[1]-v[1]*w[0]]
            norm=sqrt(sum(k*k for k in normal))
            intensity=145+int(70*abs((normal[0]*0.55-normal[1]*0.47+normal[2]*0.69)/norm)) if norm else 145
            shade=(intensity-12,intensity,intensity+15)
            draw.polygon([paper(u,v) for u,v in outline],fill=shade)
    else:
        for chain in marks:
            draw.line([paper(u,v) for u,v in chain], fill=color, width=1)
    for (u,v), s in labels:
        draw.text(paper(u,v), s, font=label, fill="#1e59a3", anchor="mm")

def show(path):
    parts = {}
    occurrences = []
    part = sketch = None
    for line in path.read_text(encoding="utf-8-sig").splitlines():
        key, _, content = line.partition(" ")
        if key == "OCCURRENCE":
            occurrences.append([content, None])
        elif key == "PART":
            part = parts[content] = {"edges": [], "triangles": [], "sketches": {}}
            sketch = None
        elif key == "SKETCH":
            sketch = part["sketches"][content] = {"curves": [], "tags": []}
        elif key == "POSE":
            occurrences[-1][1] = list(map(float, content.split()))
        elif key == "TRI":
            part["triangles"].append(list(map(float,content.split())))
        elif key == "EDGE":
            part["edges"].append(list(map(float,content.split())))
        elif key == "PLANE":
            sketch["plane"] = list(map(float,content.split()))
        elif key == "CURVE":
            sketch["curves"].append(list(map(float,content.split())))
        elif key == "DIMPOS":
            kind, *coords = content.split()
            sketch["tags"].append((kind,list(map(float,coords))))
    size = 270
    img = Image.new("RGB",(4*size,225*(len(parts)+1)),"#eef3f8")
    dr = ImageDraw.Draw(img)
    iso = (lambda a:(a[0]-a[1])*cos(radians(30)), lambda a:a[2]+(a[0]+a[1])*0.5)
    posed = []
    posed_mesh = []
    for name,p in occurrences:
        if p is None or name not in parts:continue
        for key,destination in (('edges',posed),('triangles',posed_mesh)):
            for edge in parts[name][key]:
                transformed=[]
                for j in range(0,len(edge),3):
                    local=edge[j:j+3]
                    transformed.extend(p[i]+sum(local[k]*p[3+3*k+i] for k in range(3)) for i in range(3))
                destination.append(transformed)
    projections = [(*iso,lambda a:-0.6*(a[0]+a[1])+0.6*a[2]),(lambda a:a[0], lambda a:a[2],lambda a:-a[1]),
                   (lambda a:a[1], lambda a:a[2],lambda a:a[0]),(lambda a:a[0], lambda a:a[1],lambda a:a[2])]
    views = ("Аксонометрия", "XZ", "YZ", "XY")
    for group, (name, data) in enumerate([("Сборка", {"edges":posed,"triangles":posed_mesh}), *parts.items()]):
        y=group*225
        dr.text((12,y+4),name,font=heading,fill="#152a42")
        for i, transform in enumerate(projections):
            thumb(dr,[split_points(e,transform[:2]) for e in data["edges"]],views[i],[],(i*size,y+32,size,186),"#152a42",data["triangles"],transform)
    img.save(path.with_name("Виды.png"))
    for i, (name, data) in enumerate(parts.items()):
        sketches = data["sketches"]
        if not sketches:
            continue
        page = Image.new("RGB",(1080,330*((len(sketches)+2)//3)+38),"#eef3f8")
        dr = ImageDraw.Draw(page)
        dr.text((12,8),name,font=heading,fill="#152a42")
        for j,(tag,s) in enumerate(sketches.items()):
            o=s["plane"][:3];u=s["plane"][3:6];v=s["plane"][6:9]
            transforms=tuple(lambda p, axis=axis:sum((p[k]-o[k])*axis[k] for k in range(3)) for axis in (u,v))
            labels=[]
            for kind,coords in s["tags"]:
                point=tuple(f(coords) for f in transforms)
                prefix="Ø" if "Diam" in kind else "R" if "Rad" in kind else ""
                labels.append((point,prefix+f"{coords[3]:.3f}".rstrip("0").rstrip(".")))
            thumb(dr,[split_points(p,transforms) for p in s["curves"]],tag,labels,((j%3)*360,38+(j//3)*330,360,318),"#364b64")
        page.save(path.with_name(f"Эскизы {name}.png"))

if __name__ == "__main__":
    for input_file in sorted(root.glob("*/geometry.txt")):
        try:
            show(input_file)
        except (ValueError, KeyError) as error:
            print(input_file.parent.name,error)
