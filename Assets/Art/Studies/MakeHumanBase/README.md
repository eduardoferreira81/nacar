# Base anatômica MakeHuman

body.obj contém as faces do grupo body de makehuman/data/3dobjs/base.obj,
sem os grupos auxiliares. Os índices originais foram preservados.

Origem https://github.com/makehumancommunity/makehuman/blob/a8bc2d54ff0ac92e78ff71431b1023eda42bf482/makehuman/data/3dobjs/base.obj

O cabeçalho do arquivo e a licença do projeto declaram a base CC0. A licença
completa do repositório acompanha o estudo em MakeHuman-LICENSE.md.
Esta base ainda precisa de design de figurino, rosto individual, cabelo,
materiais e revisão de deformação antes de integrar um personagem final.

## Estudo com esqueleto

nacar-anatomy-rig-study.blend contém o corpo com 17 ossos deformadores e
pesos calculados por proximidade. O script Tools/BuildNacarAnatomyStudy.py
recria o estudo. pose-study.png mostra uma pose de teste renderizada no Blender.

A malha ainda precisa de revisão dos pesos nas articulações, rosto individual,
cabelo, figurino, materiais e animações. Não está ligada ao jogo.
