# Importação de navegantes

Depois de gerar o FBX rigado e as artes originais e cadastrar o personagem em
`Assets/Resources/Characters/roster.json`, importe o modelo no Unity em lote.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/ImportNacarCharacter.ps1 -Name NovoNavegante -FileName novo-navegante -Action Attack
```

O FBX deve estar em `Assets/Resources/Characters/Models/<FileName>-rigged-v01.fbx`
e conter animações Idle e a ação escolhida (Attack, Cast ou Guard). O comando cria
o controller e o prefab, verifica as animações e valida o catálogo completo.
As artes de batalha e retrato precisam estar disponíveis nos caminhos do catálogo.
O comando não sobrescreve controllers ou prefabs existentes.
Use um único take com Idle no nome e um único take com o nome da ação.
A validação confere também se o prefab depende do FBX informado.

Para verificar um personagem já importado sem recriá-lo:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/ImportNacarCharacter.ps1 -Name Talven -FileName talven -Action Attack -ValidateOnly
```

Os logs ficam em `Library/NacarPipeline`. Feche o Editor Unity do projeto antes
de executar o comando, pois o Unity exige acesso exclusivo ao projeto.
