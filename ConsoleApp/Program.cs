using Apache.Ignite.Core;
using Apache.Ignite.Core.Cache.Configuration;
using Apache.Ignite.Core.Cache.Query;
using LibBO.BusinessObjects;
using System.Diagnostics;


var xml = @"<?xml version=""1.0"" encoding=""utf-16""?>
<igniteConfiguration clientMode=""true"" igniteInstanceName=""Cluster"" xmlns=""http://ignite.apache.org/schema/dotnet/IgniteConfigurationSection"">
<discoverySpi type=""Apache.Ignite.Core.Discovery.Tcp.TcpDiscoverySpi"" localPortRange=""1"">
<ipFinder type=""Apache.Ignite.Core.Discovery.Tcp.Static.TcpDiscoveryStaticIpFinder"">
<endpoints>
<string>10.0.10.82:47500</string>
</endpoints>
</ipFinder>
</discoverySpi>
<communicationSpi type=""Apache.Ignite.Core.Communication.Tcp.TcpCommunicationSpi"">
<usePairedConnections>true</usePairedConnections>
<idleConnectionTimeout>1</idleConnectionTimeout>
</communicationSpi>
</igniteConfiguration>
";

var cfg = IgniteConfiguration.FromXml(xml);

var ignite = Ignition.Start(cfg);

var AccountCMTAConfig = new CacheConfiguration(
                "AccountCMTA",
                new QueryEntity[] { new QueryEntity(typeof(string), typeof(AccountRelationWith)) });

var AccountCMTA = ignite.GetOrCreateCache<string, AccountRelationWith>(AccountCMTAConfig);

var AccountRouteRelationConfig = new CacheConfiguration(
                "AccountRouteRelation",
                new QueryEntity[] { new QueryEntity(typeof(string), typeof(AccountRelationWith)) });

var AccountRouteRelation = ignite.GetOrCreateCache<string, AccountRelationWith>(AccountCMTAConfig);


var OptionAccountRouteRelationConfig = new CacheConfiguration(
                "OptionAccountRouteRelation",
                new QueryEntity[] { new QueryEntity(typeof(string), typeof(AccountRelationWith)) });

var OptionAccountRouteRelation = ignite.GetOrCreateCache<string, AccountRelationWith>(AccountCMTAConfig);

var EquityAccountRouteRelationConfig = new CacheConfiguration(
                "EquityAccountRouteRelation",
                new QueryEntity[] { new QueryEntity(typeof(string), typeof(AccountRelationWith)) });

var EquityAccountRouteRelation = ignite.GetOrCreateCache<string, AccountRelationWith>(AccountCMTAConfig);




Console.ReadKey();

