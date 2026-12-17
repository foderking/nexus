# NexusCBT
A high performance College Based Testing (C.B.T) software.

## Goals
- [x] Single database shared schema multi-tenant architecture
### Authentication
- [x] Federated Identity authentication architecture
- [ ] Support for new user provisioning
- [ ] MFA and step up authentication for sensitive operations
- [ ] Authentication audit trail
- [ ] Login rate-limiting
### Authorization
- [ ] Role-based authorization with additional support for resource based authorization


## Performance
Targetting 200ms p95, 500ms p99 for reads and 500ms p95, 1s p99 for writes

Overall application should respond under 1 second.