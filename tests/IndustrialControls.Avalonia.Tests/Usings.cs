global using Xunit;

// Avalonia property metadata is shared by all controls, including unattached ones.
// Serializing only the Headless collection does not protect the other collections.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
