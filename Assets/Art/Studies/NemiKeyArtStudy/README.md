# Reconstrução de Nemi a partir da arte v02

TripoSR, resolução de extração 256, textura 1024, inferência CUDA e extração
de superfície em CPU. As três prévias mostram a saída exportada e renderizada
no Blender com a textura original.

## Resultado reprovado

A imagem frontal gerou volumes fundidos e ondulações extensas. A silhueta,
o rosto e o cajado não são recuperáveis com confiança nessa malha. O OBJ
não possui rig nem topologia de deformação. Não deve ser usado em combate.

![Frente](front.png)
![Lateral](side.png)
![Traseira](back.png)

## Próxima etapa de modelagem

Construir uma escultura com anatomia e vestuário separados, usando a arte
v02 para materiais e silhueta e a folha de vistas existente como referência
de proporções. Retopologizar articulações, criar UVs e mapas de superfície,
pesar o esqueleto e validar poses de combate. A arte 2,5D permanece como
apresentação temporária até haver um modelo aprovado visualmente.
