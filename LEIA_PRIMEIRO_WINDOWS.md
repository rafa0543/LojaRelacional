# EXECUTAR NO WINDOWS — versão ajustada

Esta versão foi ajustada para remover as dependências de compilação **Android** e **Tizen**, e para definir explicitamente **Microsoft.Maui.Controls 10.0.0** no arquivo `.csproj`. As telas agora usam `DisplayAlertAsync` e o seletor de data valida valores nulos (`DateTime?`) exigidos pelo .NET MAUI 10.

## Passo a passo
1. **Feche o Visual Studio.**
2. Extraia este ZIP em uma **pasta nova**, sem misturar com o projeto anterior.
3. Abra `LojaRelacional/LojaRelacional.sln` no Visual Studio.
4. Selecione **Windows Machine**, se essa opção aparecer. O nome `LojaRelacional` no botão verde é normal.
5. No Visual Studio, acesse **Compilar > Limpar Solução** e depois **Compilar > Recompilar Solução**.
6. Se a compilação terminar sem erros, pressione **F5**.

## Se aparecer `maui-windows` ou workload MAUI ausente
1. Feche o Visual Studio.
2. Abra o aplicativo **Visual Studio Installer** no menu Iniciar do Windows.
3. Clique **Modificar** na sua instalação.
4. Em **Cargas de Trabalho**, marque **Desenvolvimento de interface do usuário de aplicativo multiplataforma .NET** (também pode aparecer como **.NET Multi-platform App UI development** ou .NET MAUI).
5. Instale e reabra o projeto.

Opcional, em um terminal de desenvolvedor, com o SDK .NET 10 presente:
```powershell
dotnet workload list
dotnet workload restore
```

Se não funcionar, encaminhe a lista dos **primeiros erros da compilação** (não apenas os avisos).

## Limitação da verificação
Não foi possível compilar ou executar a interface MAUI neste ambiente porque o SDK do .NET não está instalado aqui. O arquivo de projeto foi verificado estaticamente e os testes SQLite do repositório são independentes da interface MAUI.


## Correções desta versão
- Alteradas as 17 chamadas `DisplayAlert(...)` para `DisplayAlertAsync(...)` para atender ao .NET MAUI 10.
- Em `Pages/PaginaCompras.cs`, a data da compra passa por validação de nulo antes de ser enviada ao banco: `DateTime?` -> `DateTime`.
- Projeto continua configurado exclusivamente para Windows.

**Observação:** os testes executados aqui verificam o esquema SQLite e uma checagem estática do código. A compilação/execução MAUI precisa ser realizada no Visual Studio com o SDK e cargas de trabalho instalados.
