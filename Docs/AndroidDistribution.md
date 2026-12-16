# Distribuição Android

`Tools/BuildAndroid.ps1` gera o APK de teste com ARM64 e ARMv7. Use `-AppBundle` para gerar `Builds/Android/NacarEcos.aab` para avaliação de distribuição.

O projeto usa Unity 2021.1 e o SDK Android 29 instalado. O AAB local ainda exige atualização da cadeia de ferramentas, target SDK e assinatura de upload antes de submissão. Não publique o artefato de teste como versão comercial.

Em dezembro de 2026, novos jogos enviados ao Google Play precisam de target API 36 ou superior e formato App Bundle. Consulte os requisitos vigentes antes da publicação.

https://developer.android.com/google/play/requirements/target-sdk
https://developer.android.com/guide/app-bundle

Após atualizar Unity, SDK, NDK e Gradle, validar o manifesto final, as bibliotecas de 64 bits, a assinatura de upload e a execução em aparelhos reais. A publicação também depende da conta e dos requisitos de acesso ao Play Console.
