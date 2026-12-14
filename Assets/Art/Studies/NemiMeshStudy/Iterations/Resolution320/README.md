# Nemi — teste de extração em resolução 320

Variante experimental do estudo de malha. Não está ligada às cenas nem incluída nas builds do jogo.

## Comparação com a resolução 256

| Medida | Resolução 256 | Resolução 320 |
|---|---:|---:|
| Vértices | 74.578 | 122.522 |
| Faces triangulares | 92.524 | 150.880 |
| OBJ | 11,6 MB | 19,3 MB |
| Atlas UV | 1024 px | 1024 px |
| Extração da superfície | 33,5 s | 76,2 s |
| Bake da textura | 50,5 s | 187,6 s |

A comparação das prévias frontal e lateral não mostrou ganho visual relevante. O aumento de resolução elevou bastante o custo de geração e o tamanho do arquivo, sem corrigir os problemas de forma no rosto, mãos e manto. Portanto, a versão 256 segue como referência mais leve, e esta variante fica guardada para comparação técnica.

## Prévia no Unity

![Vista frontal da variante de resolução 320](preview-unity-front.png)

![Vista lateral da variante de resolução 320](preview-unity-side.png)

## Limites

A malha continua estática, sem esqueleto, pesos, animações ou topologia preparada para deformação. Ela não é um modelo final de personagem. O próximo passo de qualidade deve ser uma modelagem retopologizada e rigável orientada pela folha de vistas, em vez de simplesmente aumentar a resolução de extração.
