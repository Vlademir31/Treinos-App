# Decisões do TreinosApp

## DEC-001 — Aplicativo multiplataforma

Status: Aprovada.

O sistema atenderá Web, Android e iOS.

Será utilizada uma base compartilhada com React Native, Expo e TypeScript.

## DEC-002 — Backend

Status: Aprovada.

O backend será desenvolvido em C# com ASP.NET Core e .NET 10.

## DEC-003 — Banco de dados

Status: Aprovada.

O banco de dados será PostgreSQL 18.

Ambiente local definido:
- Host: 127.0.0.1
- Porta: 5433
- Banco: app_treinos
- Usuário da aplicação: app_treinos

## DEC-004 — Separação de responsabilidades

Status: Aprovada.

O domínio deverá permanecer independente de frameworks, persistência e interfaces externas.

## DEC-005 — Documentação contínua

Status: Aprovada.

Ao final de cada etapa concluída:
- Atualizar o README quando necessário.
- Registrar decisões técnicas.
- Atualizar o progresso.
- Registrar validações realizadas.
- Identificar a próxima etapa.

## DEC-006 — Isolamento do projeto

Status: Aprovada.

O TreinosApp será desenvolvido de forma independente do projeto EsteticaAutomotiva.

## DEC-007 — Segurança de credenciais

Status: Aprovada.

Senhas e credenciais não deverão ser armazenadas diretamente no código-fonte ou em arquivos versionados.

## DEC-008 — Plataforma multiempresa e individual

Status: Aprovada.

O TreinosApp será uma plataforma SaaS que atenderá academias, profissionais independentes e pessoas que utilizam a aplicação individualmente.

A plataforma terá uma única base de aplicação para Web, Android e iOS, sem separar academias e usuários individuais em aplicativos distintos.

## DEC-009 — Conta individual por pessoa

Status: Aprovada.

Cada pessoa deverá possuir sua própria conta, com credenciais individuais de acesso.

Não haverá acesso aos recursos privados sem autenticação.

Uma mesma pessoa poderá atuar como aluno, instrutor, nutricionista ou administrador, conforme seus vínculos e permissões.

Não serão utilizadas contas compartilhadas entre alunos, profissionais ou organizações.

## DEC-010 — Organizações, vínculos e permissões

Status: Aprovada.

Academias e demais organizações terão seus próprios ambientes administrativos.

Os vínculos entre alunos, profissionais e organizações determinarão os acessos permitidos.

Uma pessoa poderá possuir vínculos com mais de uma organização ou profissional, sem duplicação de sua conta pessoal.

Os profissionais não terão acesso automático a informações de outras áreas de atuação.

Administradores terão permissões delimitadas pelo contexto de sua organização, sem acesso indiscriminado aos dados pessoais dos participantes.

## DEC-011 — Propriedade e continuidade dos dados pessoais

Status: Aprovada.

Os dados pessoais e o histórico individual de cada aluno deverão permanecer associados à sua própria conta.

O encerramento de vínculo com academia ou profissional não eliminará automaticamente o histórico pessoal do aluno.

A troca de instrutor ou nutricionista não apagará registros anteriores.

O encerramento de vínculos deverá revogar os acessos operacionais correspondentes, respeitando obrigações legais de retenção e proteção dos dados.

## DEC-012 — Gestão de academias

Status: Aprovada.

Academias poderão cadastrar e administrar seus alunos, instrutores, serviços e atividades.

Cada aluno terá conta individual e acesso restrito às próprias informações.

Instrutores e demais profissionais atuarão conforme os vínculos e as permissões concedidas pela organização.

## DEC-013 — Instrutores independentes pessoa jurídica

Status: Aprovada.

O TreinosApp terá uma área profissional para instrutores PJ que trabalham de forma independente.

O instrutor independente poderá:

- Administrar seu cadastro profissional e seus alunos.
- Convidar e vincular alunos que possuam contas individuais.
- Elaborar, atribuir e atualizar planos de treino.
- Acompanhar execuções, avaliações e evolução.
- Registrar feedbacks por sessão e por exercício.
- Configurar disponibilidade e horários de atendimento.
- Administrar agendamentos, confirmações, cancelamentos e reagendamentos.
- Consultar o histórico dos atendimentos e dos acompanhamentos.

O instrutor terá acesso somente aos alunos vinculados e às informações autorizadas para sua atuação.

## DEC-014 — Acompanhamento profissional e nutricional

Status: Aprovada.

A plataforma permitirá acompanhamento por instrutores e nutricionistas, tanto vinculados a academias quanto independentes.

Cada profissional terá recursos e permissões próprios de sua área.

O acesso às informações dos alunos dependerá dos vínculos, das autorizações e da finalidade do acompanhamento.

O acompanhamento nutricional poderá ser oferecido por academias ou contratado individualmente pelo usuário.

## DEC-015 — Agendamentos profissionais

Status: Aprovada.

A plataforma terá uma estrutura de agendamento compartilhada entre academias e profissionais independentes.

Deverá contemplar avaliações iniciais, aulas individuais, atividades em grupo quando aplicável, sessões de acompanhamento e reavaliações.

Os agendamentos deverão considerar disponibilidade profissional, horários, conflitos, confirmação, cancelamento, reagendamento e histórico.

As regras específicas poderão variar conforme a organização ou o profissional, sem duplicar desnecessariamente a estrutura de agendamento.

## DEC-016 — Planejamento e atribuição de treinos

Status: Aprovada.

Os instrutores poderão avaliar as condições e os objetivos dos alunos, elaborar planos de treino e atribuir exercícios conforme a necessidade individual.

Alunos vinculados a academias terão treinos previamente preparados e atribuídos pelos instrutores responsáveis.

O planejamento poderá ser atualizado sem apagar o histórico dos treinos anteriores.

O sistema deverá contemplar diferentes modalidades, exercícios com e sem equipamentos e parâmetros de execução adequados a cada exercício.

## DEC-017 — Avaliações e feedbacks por sessão

Status: Aprovada.

O instrutor poderá registrar avaliações por sessão e por exercício, incluindo postura, posicionamento, execução, condicionamento, dificuldades e pontos de melhoria.

O aluno poderá consultar os feedbacks e registrar sua própria execução, cargas, repetições, esforço, dificuldade e como se sentiu.

As informações deverão identificar sua origem: observação profissional, relato do aluno ou dado importado de dispositivo.

As avaliações registradas deverão preservar o histórico, sem sobrescrever registros anteriores.

## DEC-018 — Adequação dos exercícios e adaptações individuais

Status: Aprovada.

Antes da atribuição e execução de exercícios, deverão ser consideradas as condições, limitações, desconfortos e orientações profissionais informadas pelo aluno.

O sistema poderá sinalizar possíveis incompatibilidades para avaliação do profissional.

Caberá ao profissional decidir pela liberação, adaptação, substituição ou impedimento temporário do exercício, registrando sua decisão.

O sistema não deverá diagnosticar condições de saúde nem liberar automaticamente exercícios com base em regras genéricas.

O aluno poderá informar desconforto ou dor durante a execução, permitindo avaliação e eventual adaptação do treino.

## DEC-019 — Acessibilidade e inclusão

Status: Aprovada.

A acessibilidade será um princípio transversal da plataforma, contemplando pessoas com deficiência, pessoas autistas e pessoas com outras necessidades específicas.

Os recursos deverão ser personalizáveis conforme as necessidades e preferências individuais, sem presumir que pessoas com a mesma condição tenham capacidades ou necessidades iguais.

A plataforma deverá considerar:

- Acessibilidade visual, incluindo contraste, tamanho de texto e leitores de tela.
- Acessibilidade auditiva, com instruções escritas, legendas e alertas visuais.
- Acessibilidade motora, com navegação simplificada e áreas de toque adequadas.
- Acessibilidade cognitiva, com linguagem simples, instruções curtas e sequências previsíveis.
- Acessibilidade sensorial, com controle de sons, animações, vibrações e estímulos.

Deverá permitir preferências de comunicação, antecipação da rotina, pausas e redução de estímulos quando necessário.

## DEC-020 — Treinos adaptados e demonstrações acessíveis

Status: Aprovada.

Os exercícios poderão receber adaptações individualizadas conforme as necessidades, capacidades e orientações profissionais.

As adaptações poderão envolver posição, amplitude de movimento, apoios, equipamentos alternativos, intensidade, duração, pausas, progressão e instruções.

Cada exercício poderá possuir demonstrações animadas em loop, com movimentos e posturas adequados à execução proposta.

As demonstrações deverão contemplar, quando aplicável:

- Execução sentado ou em pé.
- Movimentos com amplitude adaptada.
- Uso de apoios e equipamentos alternativos.
- Sequência visual de início, execução e término.
- Destaque de postura, posicionamento e respiração.
- Controle de velocidade, reprodução e pausa.
- Recursos visuais e textuais complementares.

O profissional poderá selecionar ou associar demonstrações adequadas ao exercício prescrito.

As animações deverão ser leves, funcionar bem em telas pequenas e respeitar as preferências de acessibilidade.

## DEC-021 — Parâmetros de execução e temporizadores

Status: Aprovada.

O registro de execução deverá se adaptar à natureza de cada exercício.

Poderá incluir séries, repetições, carga, tempo, distância, resistência e cadência.

Exercícios por tempo e intervalos poderão utilizar cronômetros com iniciar, pausar, continuar e reiniciar, contagem crescente ou decrescente e alertas visuais ou sonoros opcionais.

O sistema deverá distinguir claramente o que foi planejado, executado e avaliado.

Quando tecnicamente possível, os temporizadores deverão continuar ou recuperar seu andamento após bloqueio de tela ou interrupção do aplicativo.

## DEC-022 — Proteção de dados pessoais e de saúde

Status: Aprovada.

Informações de saúde, deficiência, limitações e necessidades específicas serão tratadas como dados sensíveis.

O acesso deverá ser restrito à finalidade profissional autorizada, respeitando consentimento, permissões, segurança e requisitos da LGPD.

O sistema deverá preservar a origem, a autorização e a rastreabilidade dos acessos e registros pertinentes.

## DEC-023 — Modelo comercial Freemium e planos de acesso

Status: Aprovada.

A plataforma adotará um modelo comercial Freemium, combinando acesso gratuito e modalidades de assinatura.

Serão consideradas quatro famílias iniciais de planos:

- Individual Free: acesso gratuito aos recursos pessoais essenciais.
- Individual Plus: recursos individuais ampliados.
- Professional: recursos destinados à atuação de profissionais independentes, incluindo instrutores e nutricionistas.
- Academy: recursos destinados à gestão de academias e organizações.

Os planos representam modalidades comerciais e não deverão ser confundidos com identidade, papéis, permissões ou vínculos organizacionais.

A conta pessoal deverá permanecer independente da contratação de uma assinatura. Uma mesma pessoa poderá possuir vínculos com diferentes profissionais e organizações, respeitando os respectivos contextos e permissões.

A liberação efetiva de recursos deverá considerar os direitos de acesso provenientes do plano contratado, dos vínculos vigentes e das permissões aplicáveis. O sistema deverá evitar cobranças duplicadas quando uma funcionalidade já estiver disponibilizada à pessoa por meio de um vínculo ou contexto organizacional.

As regras comerciais deverão ser configuráveis, evitando que planos, limites e funcionalidades fiquem espalhados ou fixados diretamente nas regras de negócio.

A plataforma deverá prever gestão de assinaturas e seu ciclo de vida, incluindo contratação, pagamentos, renovação, cancelamento e inadimplência. As regras específicas de cobrança, períodos de validade, tolerâncias e restrições serão detalhadas em etapa própria.

O encerramento de uma assinatura ou de um vínculo profissional ou organizacional não deverá apagar a conta pessoal nem o histórico pertencente ao usuário.

Segurança, privacidade, proteção de dados pessoais, acessibilidade e requisitos essenciais de proteção dos usuários deverão ser aplicados transversalmente, sem depender da modalidade comercial contratada.

Preços, períodos de teste, descontos, limites quantitativos e a distribuição definitiva de funcionalidades entre os planos permanecerão pendentes de estudo de custos e viabilidade comercial.

## DEC-024 — Compartilhamento integrado com redes sociais

Status: Aprovada.

A plataforma deverá oferecer recursos integrados para facilitar o compartilhamento voluntário de conteúdos em redes sociais e serviços de comunicação externos.

O compartilhamento poderá ser iniciado a partir de diferentes áreas da plataforma, incluindo perfil, conquistas, metas, evolução, histórico e conclusão de treinos, além de frases, fotos e vídeos selecionados pelo usuário.

A experiência deverá permitir selecionar o conteúdo, escolher um destino compatível e, quando disponível, personalizar a mensagem antes de prosseguir.

A solução deverá priorizar mecanismos oficiais de compartilhamento do sistema operacional, links universais e recursos disponibilizados pelas próprias plataformas de destino.

A compatibilidade de formatos e ações deverá respeitar as capacidades, limitações, políticas e permissões de cada serviço externo. A publicação final dependerá da confirmação do usuário e dos mecanismos oferecidos pelo destino.

O Upgrade Fit não deverá armazenar credenciais, senhas, tokens de autenticação de redes sociais, publicações externas ou histórico de atividades sociais do usuário.

O compartilhamento não deverá transformar a plataforma em uma rede social própria nem exigir que o usuário conecte suas contas externas.

A arquitetura deverá permitir adicionar ou substituir destinos de compartilhamento sem reconstruir o recurso central.

A utilização deverá respeitar privacidade, consentimento, acessibilidade e proteção dos dados pessoais. O usuário deverá controlar o conteúdo que deseja compartilhar.

A integração deverá funcionar de forma compatível com as plataformas Web, Android e iOS, respeitando as diferenças técnicas de cada ambiente.
