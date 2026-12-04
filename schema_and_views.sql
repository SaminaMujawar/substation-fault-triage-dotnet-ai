CREATE TABLE InspectionLogs (
    LogId INT IDENTITY(1,1) PRIMARY KEY,
    SubstationCode VARCHAR(30) NOT NULL,
    FeederId VARCHAR(30) NULL,
    SubmittedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    RawNotes NVARCHAR(MAX) NOT NULL,
    EquipmentType VARCHAR(50) NULL,
    RiskSeverity VARCHAR(20) NULL, -- Routine, Watchlist, Critical
    RecommendedAction NVARCHAR(500) NULL,
    RequiresManualReview BIT NOT NULL DEFAULT 1,
    ProcessedAt DATETIME2 NULL
);

CREATE INDEX IX_InspectionLogs_Severity_Date
ON InspectionLogs (RiskSeverity, SubmittedAt DESC);

GO

-- Control-room view: surfaces critical faults and fallback items immediately
CREATE VIEW vw_ControlRoomPriorityQueue AS
SELECT
    LogId,
    SubstationCode,
    FeederId,
    SubmittedAt,
    EquipmentType,
    RiskSeverity,
    RecommendedAction,
    RequiresManualReview,
    RawNotes
FROM InspectionLogs
WHERE RiskSeverity = 'Critical'
   OR RequiresManualReview = 1;
GO
