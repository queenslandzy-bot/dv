import UnityPy

env = UnityPy.load("globalgamemanagers")
for obj in env.objects:
    if obj.type.name == "QualitySettings":
        tree = obj.read_typetree()
        highest = len(tree["m_QualitySettings"]) - 1
        tree["m_CurrentQuality"] = highest
        for q in tree["m_QualitySettings"]:
            q["antiAliasing"] = 4
            q["anisotropicTextures"] = 2
            q["masterTextureLimit"] = 0
        obj.save_typetree(tree)
        print("Sukses! Profil diubah ke level:", highest)

with open("globalgamemanagers_new", "wb") as f:
    f.write(env.file.save())
  
