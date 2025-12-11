# Informações do Bot - Tarefas UniBF

## Dados da Aplicação Discord

- **Application ID**: `1448646393110728901`
- **Public Key**: `b541872319751541b8dd52895f15a45817236cbf55cd1dfac0f48efc97cfc08d`

## Link de Convite

Use este link para adicionar o bot ao seu servidor:

```
https://discord.com/oauth2/authorize?client_id=1448646393110728901&permissions=8192&scope=bot%20applications.commands
```

Ou com permissões completas recomendadas:

```
https://discord.com/oauth2/authorize?client_id=1448646393110728901&permissions=2048&scope=bot%20applications.commands
```

## Permissões Necessárias

O bot precisa das seguintes permissões:
- ✅ **Read Messages/View Channels** (1024)
- ✅ **Send Messages** (2048)
- ✅ **Manage Messages** (8192)
- ✅ **Embed Links** (16384)
- ✅ **Read Message History** (65536)
- ✅ **Use Slash Commands** (incluído no scope)

**Permissões totais recomendadas**: `2048` (Send Messages) + `8192` (Manage Messages) = `10240`

## Configuração no Discord Developer Portal

1. Acesse: https://discord.com/developers/applications/1448646393110728901
2. Vá em **Bot** para configurar o token
3. Vá em **OAuth2 > URL Generator** para gerar links de convite personalizados

## Notas Importantes

⚠️ **NUNCA compartilhe seu TOKEN do bot publicamente!**

- O Application ID e Public Key podem ser públicos
- O TOKEN deve ser mantido em segredo
- Use variáveis de ambiente para armazenar o TOKEN

## Verificação de Interações (Webhooks)

Se você planeja usar webhooks em vez do gateway, a public key é necessária para verificar as interações:

```
Public Key: b541872319751541b8dd52895f15a45817236cbf55cd1dfac0f48efc97cfc08d
```

No entanto, este bot usa o Gateway do Discord, então a public key não é necessária para o funcionamento básico.

