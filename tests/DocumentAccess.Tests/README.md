Run the document access regression tests with:

```sh
dotnet test tests/DocumentAccess.Tests/DocumentAccess.Tests.csproj
```

The tests use mocked services and an EF in-memory database; they do not contact AWS or PostgreSQL.

Documents are now scoped to the authenticated local user. Existing rows without a user ID are intentionally excluded; assign a user explicitly after checking the data.

New S3 uploads use `documents/{localUserId:N}/{uploadId:N}/{filename}`. Creating a document with a file URL outside the current user's folder is rejected. Download signing uses `GET /api/documents/presigned-url?documentId={id}` instead of a caller-supplied `fileName` key, and checks both document access and the key's user folder. Old keys outside that folder are not signed by this endpoint.

This step does not verify an upload's existence in S3 or combine document creation and event linking. Those changes belong to the upload completion flow.
