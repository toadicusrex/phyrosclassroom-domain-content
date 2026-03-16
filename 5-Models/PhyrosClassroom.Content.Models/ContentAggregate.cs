namespace PhyrosClassroom.Content.Models;

public sealed class ContentAggregate
{
    private readonly List<ContentEventRecord> _events = [];

    private ContentAggregate()
    {
    }

    public Guid ContentId { get; private set; }
    public string ContentCode { get; private set; } = string.Empty;
    public string SubjectId { get; private set; } = string.Empty;
    public Guid? SourceRegistrationId { get; private set; }
    public string? SourceRegistrationStatus { get; private set; }
    public DateTimeOffset? SourceRegistrationUpdatedAtUtc { get; private set; }
    public string ContentName { get; private set; } = string.Empty;
    public bool WantsEmailNotifications { get; private set; }
    public bool WantsSmsNotifications { get; private set; }
    public string? OnboardingStatus { get; private set; }
    public IReadOnlyList<ContentContact> Contacts { get; private set; } = [];
    public IReadOnlyList<ContentStudent> Students { get; private set; } = [];
    public string GivenName { get; private set; } = string.Empty;
    public string FamilyName { get; private set; } = string.Empty;
    public string? SourceSystem { get; private set; }
    public string? SourceReference { get; private set; }
    public DateOnly? BirthDate { get; private set; }
    public string? GradeLevel { get; private set; }
    public string? PrimaryGuardianName { get; private set; }
    public string? PrimaryGuardianEmail { get; private set; }
    public bool HasMedicalAlert { get; private set; }
    public string? MedicalNotes { get; private set; }
    public bool HasIep { get; private set; }
    public IReadOnlyList<ContentDocumentReference> Documents { get; private set; } = [];
    public IReadOnlyList<ContentRecordNote> Notes { get; private set; } = [];
    public DateTimeOffset RegisteredAtUtc { get; private set; }
    public IReadOnlyList<ContentEventRecord> Events => _events;

    public static ContentAggregate Register(
        Guid contentId,
        string contentCode,
        string givenName,
        string familyName,
        DateTimeOffset occurredUtc,
        string subjectId = "",
        string contentName = "",
        bool wantsEmailNotifications = false,
        bool wantsSmsNotifications = false,
        string? onboardingStatus = null,
        IReadOnlyList<ContentContact>? contacts = null,
        IReadOnlyList<ContentStudent>? students = null,
        Guid? sourceRegistrationId = null,
        string? sourceRegistrationStatus = null,
        DateTimeOffset? sourceRegistrationUpdatedAtUtc = null,
        string? sourceSystem = null,
        string? sourceReference = null)
    {
        var aggregate = new ContentAggregate();
        aggregate.Apply(
            new ContentEventRecord(
                contentId,
                "ContentRegistered",
                occurredUtc,
                contentCode,
                givenName.Trim(),
                familyName.Trim(),
                string.IsNullOrWhiteSpace(sourceSystem) ? null : sourceSystem.Trim(),
                string.IsNullOrWhiteSpace(sourceReference) ? null : sourceReference.Trim(),
                null,
                null,
                null,
                null,
                false,
                null,
                false,
                null,
                null,
                string.IsNullOrWhiteSpace(subjectId) ? string.Empty : subjectId.Trim(),
                sourceRegistrationId,
                string.IsNullOrWhiteSpace(sourceRegistrationStatus) ? null : sourceRegistrationStatus.Trim(),
                sourceRegistrationUpdatedAtUtc,
                string.IsNullOrWhiteSpace(contentName) ? string.Empty : contentName.Trim(),
                wantsEmailNotifications,
                wantsSmsNotifications,
                string.IsNullOrWhiteSpace(onboardingStatus) ? null : onboardingStatus.Trim(),
                contacts?.ToArray(),
                students?.ToArray()));

        return aggregate;
    }

    public static ContentAggregate? Rehydrate(IEnumerable<ContentEventRecord> eventHistory)
    {
        var aggregate = new ContentAggregate();

        foreach (var contentEvent in eventHistory.OrderBy(eventItem => eventItem.OccurredUtc))
        {
            aggregate.Apply(contentEvent);
        }

        return aggregate._events.Count == 0 ? null : aggregate;
    }

    public static ContentAggregate? RehydrateAt(
        IEnumerable<ContentEventRecord> eventHistory,
        DateTimeOffset pointInTimeUtc)
    {
        return Rehydrate(eventHistory.Where(eventItem => eventItem.OccurredUtc <= pointInTimeUtc));
    }

    public ContentReadModel ToReadModel()
    {
        return new ContentReadModel(
            ContentId,
            ContentCode,
            GivenName,
            FamilyName,
            RegisteredAtUtc,
            SourceSystem,
            SourceReference,
            BirthDate,
            GradeLevel,
            PrimaryGuardianName,
            PrimaryGuardianEmail,
            HasMedicalAlert,
            MedicalNotes,
            HasIep,
            Documents,
            Notes,
            SubjectId,
            SourceRegistrationId,
            SourceRegistrationStatus,
            SourceRegistrationUpdatedAtUtc,
            ContentName,
            WantsEmailNotifications,
            WantsSmsNotifications,
            OnboardingStatus,
            Contacts,
            Students,
            _events.LastOrDefault()?.OccurredUtc ?? RegisteredAtUtc);
    }

    public void UpdateProfile(
        string contentName,
        bool wantsEmailNotifications,
        bool wantsSmsNotifications,
        string? onboardingStatus,
        IReadOnlyList<ContentContact> contacts,
        IReadOnlyList<ContentStudent> students,
        Guid? sourceRegistrationId,
        string? sourceRegistrationStatus,
        DateTimeOffset? sourceRegistrationUpdatedAtUtc,
        DateOnly? birthDate,
        string? gradeLevel,
        string? primaryGuardianName,
        string? primaryGuardianEmail,
        bool hasMedicalAlert,
        string? medicalNotes,
        bool hasIep,
        IReadOnlyList<ContentDocumentReference> documents,
        IReadOnlyList<ContentRecordNote> notes,
        DateTimeOffset occurredUtc)
    {
        Apply(new ContentEventRecord(
            ContentId,
            "ContentProfileUpdated",
            occurredUtc,
            ContentCode,
            GivenName,
            FamilyName,
            SourceSystem,
            SourceReference,
            birthDate,
            string.IsNullOrWhiteSpace(gradeLevel) ? null : gradeLevel.Trim(),
            string.IsNullOrWhiteSpace(primaryGuardianName) ? null : primaryGuardianName.Trim(),
            string.IsNullOrWhiteSpace(primaryGuardianEmail) ? null : primaryGuardianEmail.Trim(),
            hasMedicalAlert,
            string.IsNullOrWhiteSpace(medicalNotes) ? null : medicalNotes.Trim(),
            hasIep,
            documents.ToArray(),
            notes.ToArray(),
            SubjectId,
            sourceRegistrationId,
            string.IsNullOrWhiteSpace(sourceRegistrationStatus) ? null : sourceRegistrationStatus.Trim(),
            sourceRegistrationUpdatedAtUtc,
            string.IsNullOrWhiteSpace(contentName) ? ContentName : contentName.Trim(),
            wantsEmailNotifications,
            wantsSmsNotifications,
            string.IsNullOrWhiteSpace(onboardingStatus) ? null : onboardingStatus.Trim(),
            contacts.ToArray(),
            students.ToArray()));
    }

    private void Apply(ContentEventRecord contentEvent)
    {
        ContentId = contentEvent.ContentId;
        ContentCode = contentEvent.ContentCode;
        SubjectId = contentEvent.SubjectId;
        SourceRegistrationId = contentEvent.SourceRegistrationId;
        SourceRegistrationStatus = contentEvent.SourceRegistrationStatus;
        SourceRegistrationUpdatedAtUtc = contentEvent.SourceRegistrationUpdatedAtUtc;
        ContentName = contentEvent.ContentName;
        WantsEmailNotifications = contentEvent.WantsEmailNotifications;
        WantsSmsNotifications = contentEvent.WantsSmsNotifications;
        OnboardingStatus = contentEvent.OnboardingStatus;
        Contacts = contentEvent.Contacts ?? [];
        Students = contentEvent.Students ?? [];
        GivenName = contentEvent.GivenName;
        FamilyName = contentEvent.FamilyName;
        SourceSystem = contentEvent.SourceSystem;
        SourceReference = contentEvent.SourceReference;
        BirthDate = contentEvent.BirthDate;
        GradeLevel = contentEvent.GradeLevel;
        PrimaryGuardianName = contentEvent.PrimaryGuardianName;
        PrimaryGuardianEmail = contentEvent.PrimaryGuardianEmail;
        HasMedicalAlert = contentEvent.HasMedicalAlert;
        MedicalNotes = contentEvent.MedicalNotes;
        HasIep = contentEvent.HasIep;
        Documents = contentEvent.Documents ?? [];
        Notes = contentEvent.Notes ?? [];

        if (RegisteredAtUtc == default)
        {
            RegisteredAtUtc = contentEvent.OccurredUtc;
        }

        _events.Add(contentEvent);
    }
}
